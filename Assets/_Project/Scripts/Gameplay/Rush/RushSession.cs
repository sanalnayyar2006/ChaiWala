using System;
using System.Collections.Generic;
using ChaiWala.Core.Clock;
using ChaiWala.Core.Randomness;
using ChaiWala.Gameplay.Content;
using ChaiWala.Gameplay.Customers;
using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Recipes;
using ChaiWala.Gameplay.Reputation;
using ChaiWala.Gameplay.Rush.Snapshots;
using UnityEngine;

namespace ChaiWala.Gameplay.Rush
{
    public enum RushPhase
    {
        NotStarted,

        /// <summary>Customers are arriving.</summary>
        Open,

        /// <summary>The clock hit the end of the rush: no arrivals; the order in progress can be finished.</summary>
        Closing,

        Finished,
    }

    /// <summary>
    /// One day's rush: starts the clock, spawns customers into the queue, runs the stove, the fryer, the kettle
    /// and the chai wala's service, and reports a <see cref="DaySummary"/> when the rush is over and
    /// the last job in progress is done. Every customer rates the day (served, left waiting or walked past)
    /// through <see cref="ICustomerRating"/>. The kettle starts each day empty. Call <see cref="Tick"/> every frame.
    /// </summary>
    public sealed class RushSession : IDisposable
    {
        private readonly IGameClock _clock;
        private readonly CustomerSpawner _spawner;
        private readonly ICustomerRating _rating;
        private readonly IBrewRules _brewRules;
        private int _day;
        private int _served;
        private int _lost;
        private int _missed;
        private long _coinsEarned;
        private float _ratingSum;
        private int _ratingCount;

        public RushSession(
            RushConfig config,
            IGameClock clock,
            ICoinWallet wallet,
            IRandomSource random,
            IReadOnlyList<CustomerDefinition> customers,
            int stageNumber,
            ServiceLayout layout,
            IBrewRules brewRules,
            ICustomerRating rating)
        {
            _rating = rating ?? throw new ArgumentNullException(nameof(rating));
            _brewRules = brewRules ?? throw new ArgumentNullException(nameof(brewRules));
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            Queue = new CustomerQueue(config.QueueCapacity);
            Stove = new Stove();
            Fryer = new Stove();
            Kettle = new Kettle(brewRules);
            Character = new ChaiWalaCharacter(layout.Start, config.WalkSpeed);
            Service = new ServiceFlow(Character, Stove, Fryer, Kettle, Queue, wallet, layout, brewRules);
            _spawner = new CustomerSpawner(config, random, customers, stageNumber);

            _spawner.Spawned += OnSpawned;
            Queue.Left += OnCustomerLeft;
            Service.Served += OnServed;
        }

        public RushPhase Phase { get; private set; } = RushPhase.NotStarted;

        public CustomerQueue Queue { get; }

        public Stove Stove { get; }

        /// <summary>Cooks one snack at a time. Only in use when <see cref="HasFryer"/>.</summary>
        public Stove Fryer { get; }

        /// <summary>True if customers can order snacks at this stage, so the stall shows its fryer.</summary>
        public bool HasFryer => _spawner.HasSnacks;

        public Kettle Kettle { get; }

        /// <summary>Drinks ordered at this stage, offered when filling the kettle.</summary>
        public IReadOnlyList<RecipeDefinition> FillRecipes => _spawner.Orders;

        /// <summary>True once a helper is hired, so the stall shows him. Read live: hiring mid-rush applies at once.</summary>
        public bool HasHelper => _brewRules.HasOrderHelper;

        public ChaiWalaCharacter Character { get; }

        public ServiceFlow Service { get; }

        /// <summary>Raised when an arrival finds the line full and walks away.</summary>
        public event Action<Customer> CustomerMissed;

        public event Action<DaySummary> Finished;

        public void Start()
        {
            if (Phase != RushPhase.NotStarted)
            {
                throw new InvalidOperationException($"Rush is already {Phase}.");
            }

            _clock.DayEnded += OnDayEnded;
            _clock.StartNextDay();
            _day = _clock.Day;
            Phase = RushPhase.Open;
        }

        /// <summary>
        /// Continues a saved rush instead of <see cref="Start"/>. The clock must already be restored
        /// to the saved day and time; it is resumed if the rush was still open. Saved customers or
        /// recipes that no longer exist in content are dropped.
        /// </summary>
        public void Resume(RushSnapshot snapshot, IContentDatabase content)
        {
            if (snapshot == null)
            {
                throw new ArgumentNullException(nameof(snapshot));
            }

            if (content == null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            if (Phase != RushPhase.NotStarted)
            {
                throw new InvalidOperationException($"Rush is already {Phase}.");
            }

            if (snapshot.Phase is not (RushPhase.Open or RushPhase.Closing))
            {
                throw new ArgumentException($"Only an open or closing rush can resume, not {snapshot.Phase}.", nameof(snapshot));
            }

            var savedCustomers = RestoreQueue(snapshot.Queue, content);
            RestoreKettle(snapshot.Kettle ?? new KettleSnapshot(), content);
            RestoreCharacter(snapshot.Character ?? new CharacterSnapshot());
            RestoreService(snapshot.Service ?? new ServiceSnapshot(), savedCustomers, content);
            RestoreStove(snapshot.Stove ?? new StoveSnapshot(), content);
            RestoreFryer(snapshot.Fryer ?? new StoveSnapshot(), content);
            _spawner.Restore(snapshot.SpawnedCount, snapshot.SecondsUntilNextArrival, snapshot.SpawnerStopped);
            _served = Math.Max(0, snapshot.Served);
            _lost = Math.Max(0, snapshot.Lost);
            _missed = Math.Max(0, snapshot.Missed);
            _coinsEarned = Math.Max(0L, snapshot.CoinsEarned);
            var ratingValid = snapshot.RatingCount > 0 && snapshot.RatingSum >= 0f && !float.IsInfinity(snapshot.RatingSum);
            _ratingCount = ratingValid ? snapshot.RatingCount : 0;
            _ratingSum = ratingValid ? snapshot.RatingSum : 0f;

            _clock.DayEnded += OnDayEnded;
            _day = _clock.Day;
            Phase = RushPhase.Open;
            if (snapshot.Phase == RushPhase.Open && _clock.IsDayActive)
            {
                _clock.Resume();
            }
            else
            {
                BeginClosing();
            }
        }

        /// <returns>The rush's current state, or null if it is not running (not started or finished).</returns>
        public RushSnapshot CaptureSnapshot()
        {
            if (Phase is not (RushPhase.Open or RushPhase.Closing))
            {
                return null;
            }

            var snapshot = new RushSnapshot
            {
                Phase = Phase,
                Served = _served,
                Lost = _lost,
                Missed = _missed,
                CoinsEarned = _coinsEarned,
                SpawnedCount = _spawner.SpawnedCount,
                SecondsUntilNextArrival = _spawner.SecondsUntilNext,
                SpawnerStopped = _spawner.IsStopped,
                RatingSum = _ratingSum,
                RatingCount = _ratingCount,
                Stove = new StoveSnapshot
                {
                    State = Stove.State,
                    RecipeId = Stove.Recipe != null ? Stove.Recipe.Id : null,
                    ElapsedSeconds = Stove.ElapsedSeconds,
                    BrewSeconds = Stove.BrewSeconds,
                },
                Fryer = new StoveSnapshot
                {
                    State = Fryer.State,
                    RecipeId = Fryer.Recipe != null ? Fryer.Recipe.Id : null,
                    ElapsedSeconds = Fryer.ElapsedSeconds,
                    BrewSeconds = Fryer.BrewSeconds,
                },
                Kettle = new KettleSnapshot
                {
                    RecipeId = Kettle.Recipe != null ? Kettle.Recipe.Id : null,
                    Cups = Kettle.Cups,
                },
                Character = new CharacterSnapshot
                {
                    X = Character.Position.x,
                    Y = Character.Position.y,
                    TargetX = Character.Target.x,
                    TargetY = Character.Target.y,
                    IsWalking = Character.IsWalking,
                },
                Service = new ServiceSnapshot
                {
                    Step = Service.Step,
                    CurrentCustomerIndex = IndexInQueue(Service.CurrentCustomer),
                    FillRecipeId = Service.FillRecipe != null ? Service.FillRecipe.Id : null,
                    PendingTap = Service.Pending,
                    PendingCustomerIndex = IndexInQueue(Service.PendingCustomer),
                    HasDrink = Service.HasDrink,
                    HasSnack = Service.HasSnack,
                    HelperSecondsRemaining = Service.HelperSecondsRemaining,
                },
            };

            foreach (var customer in Queue.Customers)
            {
                snapshot.Queue.Add(new CustomerSnapshot
                {
                    CustomerId = customer.Definition.Id,
                    OrderId = customer.Order != null ? customer.Order.Id : null,
                    SnackId = customer.Snack != null ? customer.Snack.Id : null,
                    State = customer.State,
                    PatienceRemaining = customer.PatienceRemaining,
                });
            }

            return snapshot;
        }

        public void Tick(float deltaSeconds)
        {
            if (Phase == RushPhase.Open)
            {
                _spawner.Tick(deltaSeconds);
            }

            if (Phase is RushPhase.Open or RushPhase.Closing)
            {
                Queue.Tick(deltaSeconds);
                Stove.Tick(deltaSeconds);
                Fryer.Tick(deltaSeconds);
                Service.Tick(deltaSeconds);
            }

            if (Phase == RushPhase.Closing && !Service.IsBusy)
            {
                Phase = RushPhase.Finished;
                var dayRating = _ratingCount > 0 ? _ratingSum / _ratingCount : 0f;
                Finished?.Invoke(new DaySummary(_day, _served, _lost, _missed, _coinsEarned, dayRating, _ratingCount));
            }
        }

        public void TapCustomer(Customer customer)
        {
            if (Phase is RushPhase.Open or RushPhase.Closing)
            {
                Service.TapCustomer(customer);
            }
        }

        public void TapStove()
        {
            if (Phase is RushPhase.Open or RushPhase.Closing)
            {
                Service.TapStove();
            }
        }

        public void TapFryer()
        {
            if (Phase is RushPhase.Open or RushPhase.Closing)
            {
                Service.TapFryer();
            }
        }

        public void TapKettle()
        {
            if (Phase is RushPhase.Open or RushPhase.Closing)
            {
                Service.TapKettle();
            }
        }

        /// <inheritdoc cref="ServiceFlow.TryStartFill"/>
        public bool TryStartFill(RecipeDefinition recipe)
        {
            return Phase is RushPhase.Open or RushPhase.Closing && Service.TryStartFill(recipe);
        }

        /// <inheritdoc cref="ServiceFlow.TryEmptyKettle"/>
        public bool TryEmptyKettle()
        {
            return Phase is RushPhase.Open or RushPhase.Closing && Service.TryEmptyKettle();
        }

        public void Dispose()
        {
            _clock.DayEnded -= OnDayEnded;
            _spawner.Spawned -= OnSpawned;
            Queue.Left -= OnCustomerLeft;
            Service.Served -= OnServed;
        }

        private void OnSpawned(Customer customer)
        {
            if (!Queue.TryJoin(customer))
            {
                _missed++;
                Rate(CustomerOutcome.WalkedPast, 0f);
                CustomerMissed?.Invoke(customer);
            }
        }

        private void OnCustomerLeft(Customer customer, CustomerLeaveReason reason)
        {
            _lost++;
            Rate(CustomerOutcome.LeftWaiting, 0f);
        }

        private void OnServed(Customer customer, long coins)
        {
            _served++;
            _coinsEarned += coins;

            // Patience stops draining once the order is taken, so this is what was left at that moment.
            Rate(CustomerOutcome.Served, customer.PatienceFraction);
        }

        private void Rate(CustomerOutcome outcome, float patienceFraction)
        {
            _ratingSum += _rating.Rate(outcome, patienceFraction);
            _ratingCount++;
        }

        private void OnDayEnded(int day)
        {
            if (Phase != RushPhase.Open)
            {
                return;
            }

            BeginClosing();
        }

        private void BeginClosing()
        {
            _spawner.Stop();
            Queue.DismissWaiting();
            Phase = RushPhase.Closing;
        }

        private int IndexInQueue(Customer customer)
        {
            if (customer == null)
            {
                return ServiceSnapshot.NoCustomer;
            }

            var customers = Queue.Customers;
            for (var index = 0; index < customers.Count; index++)
            {
                if (customers[index] == customer)
                {
                    return index;
                }
            }

            return ServiceSnapshot.NoCustomer;
        }

        /// <returns>Restored customers by their saved queue index; null where one could not be restored.</returns>
        private Customer[] RestoreQueue(IReadOnlyList<CustomerSnapshot> saved, IContentDatabase content)
        {
            saved ??= Array.Empty<CustomerSnapshot>();
            var byIndex = new Customer[saved.Count];
            var restored = new List<Customer>(saved.Count);
            for (var index = 0; index < saved.Count; index++)
            {
                var entry = saved[index];
                if (entry == null
                    || entry.State is not (CustomerState.Waiting or CustomerState.OrderTaken)
                    || !TryGet(content, entry.CustomerId, out CustomerDefinition definition))
                {
                    continue;
                }

                // An item that left content is dropped; a customer with nothing left to order is dropped too.
                TryGet(content, entry.OrderId, out RecipeDefinition order);
                TryGet(content, entry.SnackId, out RecipeDefinition snack);
                if (order == null && snack == null)
                {
                    continue;
                }

                var customer = new Customer(definition, order, snack, entry.State, entry.PatienceRemaining);
                byIndex[index] = customer;
                restored.Add(customer);
            }

            Queue.Restore(restored);
            return byIndex;
        }

        /// <summary>Restore after the service: a brew only belongs on the stove while the service is brewing.</summary>
        private void RestoreStove(StoveSnapshot saved, IContentDatabase content)
        {
            TryGet(content, saved.RecipeId, out RecipeDefinition recipe);
            var state = Service.Step == ServiceStep.Brewing ? saved.State : StoveState.Empty;
            Stove.Restore(state, recipe, saved.ElapsedSeconds, saved.BrewSeconds);
            if (Service.Step == ServiceStep.Brewing && Stove.State == StoveState.Empty)
            {
                // The brewing recipe is gone from content: the job cannot finish, so drop it.
                Service.Restore(ServiceStep.Idle, null, null, PendingTap.None, null);
            }
        }

        /// <summary>Restore after the service: a snack only belongs in the fryer while the service is frying.</summary>
        private void RestoreFryer(StoveSnapshot saved, IContentDatabase content)
        {
            TryGet(content, saved.RecipeId, out RecipeDefinition recipe);
            var state = Service.Step == ServiceStep.Frying ? saved.State : StoveState.Empty;
            Fryer.Restore(state, recipe, saved.ElapsedSeconds, saved.BrewSeconds);
            if (Service.Step == ServiceStep.Frying && Fryer.State == StoveState.Empty)
            {
                Service.Restore(ServiceStep.Idle, null, null, PendingTap.None, null);
            }
        }

        private void RestoreKettle(KettleSnapshot saved, IContentDatabase content)
        {
            TryGet(content, saved.RecipeId, out RecipeDefinition recipe);
            Kettle.Restore(recipe, saved.Cups);
        }

        private void RestoreCharacter(CharacterSnapshot saved)
        {
            Character.Restore(new Vector2(saved.X, saved.Y), new Vector2(saved.TargetX, saved.TargetY), saved.IsWalking);
        }

        private void RestoreService(ServiceSnapshot saved, Customer[] savedCustomers, IContentDatabase content)
        {
            var current = InQueue(savedCustomers, saved.CurrentCustomerIndex);
            TryGet(content, saved.FillRecipeId, out RecipeDefinition fill);
            var step = saved.Step;
            if (!ServiceFlow.HasJobFor(step, current, fill))
            {
                // The order's customer or the fill recipe is gone (left, or removed from content): drop the job.
                step = ServiceStep.Idle;
            }

            Service.Restore(step, current, fill, saved.PendingTap, InQueue(savedCustomers, saved.PendingCustomerIndex), saved.HasDrink, saved.HasSnack, saved.HelperSecondsRemaining);
        }

        private Customer InQueue(Customer[] savedCustomers, int index)
        {
            if (index < 0 || index >= savedCustomers.Length)
            {
                return null;
            }

            var customer = savedCustomers[index];
            return customer != null && IndexInQueue(customer) != ServiceSnapshot.NoCustomer ? customer : null;
        }

        private static bool TryGet<T>(IContentDatabase content, string id, out T definition) where T : ContentDefinition
        {
            definition = null;
            return !string.IsNullOrEmpty(id) && content.TryGet(id, out definition);
        }
    }
}
