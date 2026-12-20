using System;
using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Recipes;

namespace ChaiWala.Gameplay.Rush
{
    /// <summary>Values are saved as numbers: append new steps, never reorder.</summary>
    public enum ServiceStep
    {
        /// <summary>No order or kettle fill in progress.</summary>
        Idle,

        WalkingToTakeOrder,

        /// <summary>Order taken; waiting for a stove or kettle tap.</summary>
        HoldingOrder,

        /// <summary>Walking to the stove to brew the order or a kettle fill.</summary>
        WalkingToBrew,

        /// <summary>At the stove while it brews or holds the ready cup.</summary>
        Brewing,

        WalkingToServe,

        /// <summary>Walking to the kettle to take a stored cup for the order.</summary>
        WalkingToKettle,

        /// <summary>Carrying a freshly brewed cup to pour into the kettle.</summary>
        WalkingToPour,

        /// <summary>Walking to the fryer to cook the order's snack.</summary>
        WalkingToFry,

        /// <summary>At the fryer while it cooks or holds the ready snack.</summary>
        Frying,

        /// <summary>The helper is taking the customer's order; the chai wala stays where he is.</summary>
        HelperTakingOrder,
    }

    /// <summary>A tap remembered while the chai wala was busy, run when he is free. Saved as a number: append only.</summary>
    public enum PendingTap
    {
        None,
        Customer,
        Stove,
        Kettle,
        Fryer,
    }

    /// <summary>
    /// The chai wala's job, one at a time. An order: tap the front customer (take the order), then
    /// collect each item: tap the stove (brew one cup, tap again when ready) or the kettle if it holds
    /// that recipe for a drink, and tap the fryer (cook one snack, tap again when ready) for a snack.
    /// He holds what he has collected and serves everything in one visit for price + tip. A kettle fill: tap the stove with no order (a recipe is
    /// asked for through <see cref="FillRecipeRequested"/>), brew one cup, then tap the kettle to
    /// pour it in. Tapping the kettle with nothing in hand asks to empty it through
    /// <see cref="EmptyKettleRequested"/>. A tap made while walking, or while the stove is still
    /// brewing, is remembered (one only) and retried when he arrives or the brew finishes.
    /// </summary>
    public sealed class ServiceFlow
    {
        private readonly ChaiWalaCharacter _character;
        private readonly Stove _stove;
        private readonly Stove _fryer;
        private readonly Kettle _kettle;
        private readonly CustomerQueue _queue;
        private readonly ICoinWallet _wallet;
        private readonly ServiceLayout _layout;
        private readonly IBrewRules _brewRules;
        private PendingTap _pending;
        private Customer _pendingCustomer;
        private bool _hasDrink;
        private bool _hasSnack;
        private float _helperSecondsRemaining;

        public ServiceFlow(
            ChaiWalaCharacter character,
            Stove stove,
            Stove fryer,
            Kettle kettle,
            CustomerQueue queue,
            ICoinWallet wallet,
            ServiceLayout layout,
            IBrewRules brewRules)
        {
            _character = character ?? throw new ArgumentNullException(nameof(character));
            _stove = stove ?? throw new ArgumentNullException(nameof(stove));
            _fryer = fryer ?? throw new ArgumentNullException(nameof(fryer));
            _kettle = kettle ?? throw new ArgumentNullException(nameof(kettle));
            _queue = queue ?? throw new ArgumentNullException(nameof(queue));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _brewRules = brewRules ?? throw new ArgumentNullException(nameof(brewRules));
            _layout = layout;
        }

        public ServiceStep Step { get; private set; } = ServiceStep.Idle;

        /// <summary>The customer whose order is in progress, if any.</summary>
        public Customer CurrentCustomer { get; private set; }

        /// <summary>The recipe being brewed for the kettle, if a fill is in progress.</summary>
        public RecipeDefinition FillRecipe { get; private set; }

        public bool IsBusy => Step != ServiceStep.Idle;

        /// <summary>True when a kettle fill can start: free, standing still, and the kettle has room.</summary>
        public bool CanStartFill => Step == ServiceStep.Idle && !_character.IsWalking && _kettle.Cups < _kettle.Capacity;

        /// <summary>Raised with the customer and the coins earned (price, plus the tip if they were served in time).</summary>
        public event Action<Customer, long> Served;

        /// <summary>The stove was tapped with no order in hand: pick a recipe and call <see cref="TryStartFill"/>.</summary>
        public event Action FillRecipeRequested;

        /// <summary>The kettle was tapped with nothing in hand while it holds cups: confirm and call <see cref="TryEmptyKettle"/>.</summary>
        public event Action EmptyKettleRequested;

        internal float HelperSecondsRemaining => _helperSecondsRemaining;

        internal bool HasDrink => _hasDrink;

        internal bool HasSnack => _hasSnack;

        internal PendingTap Pending => _pending;

        internal Customer PendingCustomer => _pendingCustomer;

        /// <summary>True if <paramref name="step"/> has the job it needs: a customer for order steps, a fill recipe for pouring, either for brewing.</summary>
        internal static bool HasJobFor(ServiceStep step, Customer current, RecipeDefinition fill)
        {
            return step switch
            {
                ServiceStep.Idle => true,
                ServiceStep.WalkingToBrew or ServiceStep.Brewing => (current != null) != (fill != null),
                ServiceStep.WalkingToPour => current == null && fill != null,
                _ => current != null && fill == null,
            };
        }

        /// <summary>Puts the service back into a saved state. The character, stove and kettle are restored separately.</summary>
        internal void Restore(
            ServiceStep step,
            Customer current,
            RecipeDefinition fill,
            PendingTap pending,
            Customer pendingCustomer,
            bool hasDrink = false,
            bool hasSnack = false,
            float helperSecondsRemaining = 0f)
        {
            if (!HasJobFor(step, current, fill))
            {
                throw new ArgumentException($"Step {step} does not match the saved order or kettle fill.", nameof(step));
            }

            Step = step;
            CurrentCustomer = step == ServiceStep.Idle ? null : current;
            FillRecipe = step == ServiceStep.Idle ? null : fill;
            _hasDrink = CurrentCustomer?.Order != null && hasDrink;
            _hasSnack = CurrentCustomer?.Snack != null && hasSnack;
            _helperSecondsRemaining = step == ServiceStep.HelperTakingOrder ? Math.Max(0f, helperSecondsRemaining) : 0f;
            _pending = pending == PendingTap.Customer && pendingCustomer == null ? PendingTap.None : pending;
            _pendingCustomer = _pending == PendingTap.Customer ? pendingCustomer : null;
        }

        public void TapCustomer(Customer customer)
        {
            if (customer == null)
            {
                return;
            }

            if (_character.IsWalking)
            {
                Remember(PendingTap.Customer, customer);
                return;
            }

            if (Step == ServiceStep.Idle && customer == _queue.Front && customer.State == CustomerState.Waiting)
            {
                CurrentCustomer = customer;
                if (_brewRules.HasOrderHelper)
                {
                    _helperSecondsRemaining = _brewRules.HelperOrderSeconds;
                    Step = ServiceStep.HelperTakingOrder;
                }
                else
                {
                    WalkTo(_layout.Counter, ServiceStep.WalkingToTakeOrder);
                }
            }
        }

        public void TapStove()
        {
            if (_character.IsWalking)
            {
                Remember(PendingTap.Stove, null);
                return;
            }

            switch (Step)
            {
                case ServiceStep.Idle:
                    if (CanStartFill)
                    {
                        FillRecipeRequested?.Invoke();
                    }

                    break;
                case ServiceStep.HoldingOrder:
                    if (NeedsDrink && _stove.State == StoveState.Empty)
                    {
                        WalkTo(_layout.Stove, ServiceStep.WalkingToBrew);
                    }

                    break;
                case ServiceStep.Brewing when CurrentCustomer != null:
                    if (TakeFrom(_stove, PendingTap.Stove))
                    {
                        _hasDrink = true;
                        AfterCollecting();
                    }

                    break;
            }
        }

        public void TapFryer()
        {
            if (_character.IsWalking)
            {
                Remember(PendingTap.Fryer, null);
                return;
            }

            switch (Step)
            {
                case ServiceStep.HoldingOrder:
                    if (NeedsSnack && _fryer.State == StoveState.Empty)
                    {
                        WalkTo(_layout.Fryer, ServiceStep.WalkingToFry);
                    }

                    break;
                case ServiceStep.Frying:
                    if (TakeFrom(_fryer, PendingTap.Fryer))
                    {
                        _hasSnack = true;
                        AfterCollecting();
                    }

                    break;
            }
        }

        public void TapKettle()
        {
            if (_character.IsWalking)
            {
                Remember(PendingTap.Kettle, null);
                return;
            }

            switch (Step)
            {
                case ServiceStep.Idle:
                    if (!_kettle.IsEmpty)
                    {
                        EmptyKettleRequested?.Invoke();
                    }

                    break;
                case ServiceStep.HoldingOrder:
                    if (NeedsDrink && _kettle.HasCupOf(CurrentCustomer.Order))
                    {
                        WalkTo(_layout.Kettle, ServiceStep.WalkingToKettle);
                    }

                    break;
                case ServiceStep.Brewing when FillRecipe != null:
                    if (TakeFrom(_stove, PendingTap.Kettle))
                    {
                        WalkTo(_layout.Kettle, ServiceStep.WalkingToPour);
                    }

                    break;
            }
        }

        /// <summary>Starts brewing one cup of <paramref name="recipe"/> for the kettle.</summary>
        /// <returns>False if a fill cannot start now or the kettle cannot take that recipe.</returns>
        public bool TryStartFill(RecipeDefinition recipe)
        {
            if (!CanStartFill || !_kettle.CanPour(recipe) || _stove.State != StoveState.Empty)
            {
                return false;
            }

            FillRecipe = recipe;
            WalkTo(_layout.Stove, ServiceStep.WalkingToBrew);
            return true;
        }

        /// <returns>False if the chai wala is busy, so the kettle was left as it was.</returns>
        public bool TryEmptyKettle()
        {
            if (Step != ServiceStep.Idle)
            {
                return false;
            }

            _kettle.Empty();
            return true;
        }

        /// <summary>Call after ticking the stove.</summary>
        public void Tick(float deltaSeconds)
        {
            if (Step == ServiceStep.HelperTakingOrder)
            {
                TickHelper(deltaSeconds);
                return;
            }

            if (_character.Tick(deltaSeconds))
            {
                OnArrived();
                RunPending();
            }
            else if (Step == ServiceStep.Brewing
                     && _stove.State == StoveState.Ready
                     && _pending is PendingTap.Stove or PendingTap.Kettle)
            {
                RunPending();
            }
            else if (Step == ServiceStep.Frying && _fryer.State == StoveState.Ready && _pending == PendingTap.Fryer)
            {
                RunPending();
            }
        }

        private void OnArrived()
        {
            switch (Step)
            {
                case ServiceStep.WalkingToTakeOrder:
                    if (CurrentCustomer.State == CustomerState.Waiting && CurrentCustomer == _queue.Front)
                    {
                        CurrentCustomer.TakeOrder();
                        Step = ServiceStep.HoldingOrder;
                    }
                    else
                    {
                        FinishJob();
                    }

                    break;
                case ServiceStep.WalkingToBrew:
                    StartBrew();
                    break;
                case ServiceStep.WalkingToKettle:
                    if (_kettle.HasCupOf(CurrentCustomer.Order))
                    {
                        _kettle.TakeCup();
                        _hasDrink = true;
                        AfterCollecting();
                    }
                    else
                    {
                        Step = ServiceStep.HoldingOrder;
                    }

                    break;
                case ServiceStep.WalkingToPour:
                    if (_kettle.CanPour(FillRecipe))
                    {
                        _kettle.Pour(FillRecipe);
                    }

                    FinishJob();
                    break;
                case ServiceStep.WalkingToFry:
                    StartFry();
                    break;
                case ServiceStep.WalkingToServe:
                    Serve();
                    break;
            }
        }

        private void TickHelper(float deltaSeconds)
        {
            _helperSecondsRemaining -= deltaSeconds;
            if (_helperSecondsRemaining > 0f)
            {
                return;
            }

            _helperSecondsRemaining = 0f;
            if (CurrentCustomer.State == CustomerState.Waiting && CurrentCustomer == _queue.Front)
            {
                CurrentCustomer.TakeOrder();
                Step = ServiceStep.HoldingOrder;
                RunPending();
            }
            else
            {
                FinishJob();
            }
        }

        private bool NeedsDrink => CurrentCustomer?.Order != null && !_hasDrink;

        private bool NeedsSnack => CurrentCustomer?.Snack != null && !_hasSnack;

        /// <summary>Walks to the counter once everything ordered is in hand; otherwise waits for the next item.</summary>
        private void AfterCollecting()
        {
            if (NeedsDrink || NeedsSnack)
            {
                Step = ServiceStep.HoldingOrder;
            }
            else
            {
                WalkTo(_layout.Counter, ServiceStep.WalkingToServe);
            }
        }

        private void StartFry()
        {
            if (_fryer.State != StoveState.Empty)
            {
                Step = ServiceStep.HoldingOrder;
                return;
            }

            // The fryer has no upgrades yet, so a snack takes its base cooking time.
            _fryer.StartBrew(CurrentCustomer.Snack, CurrentCustomer.Snack.BrewSeconds);
            Step = ServiceStep.Frying;
        }

        private void StartBrew()
        {
            var recipe = CurrentCustomer != null ? CurrentCustomer.Order : FillRecipe;
            if (_stove.State != StoveState.Empty)
            {
                if (CurrentCustomer != null)
                {
                    Step = ServiceStep.HoldingOrder;
                }
                else
                {
                    FinishJob();
                }

                return;
            }

            _stove.StartBrew(recipe, _brewRules.BrewSeconds(recipe));
            Step = ServiceStep.Brewing;
        }

        /// <returns>False, and the tap is remembered, if the station has nothing ready yet.</returns>
        private bool TakeFrom(Stove station, PendingTap retry)
        {
            if (station.State != StoveState.Ready)
            {
                Remember(retry, null);
                return false;
            }

            station.TakeCup();
            return true;
        }

        private void Serve()
        {
            var customer = CurrentCustomer;
            var tip = customer.PatienceFraction >= _brewRules.TipMinPatience ? customer.Definition.Tip : 0L;
            var coins = customer.Price + tip;
            customer.Serve();
            _queue.RemoveServed(customer);
            _wallet.Add(coins);
            FinishJob();
            Served?.Invoke(customer, coins);
        }

        private void FinishJob()
        {
            CurrentCustomer = null;
            FillRecipe = null;
            _hasDrink = false;
            _hasSnack = false;
            _helperSecondsRemaining = 0f;
            Step = ServiceStep.Idle;
        }

        private void WalkTo(UnityEngine.Vector2 target, ServiceStep step)
        {
            Step = step;
            _character.WalkTo(target);
        }

        private void Remember(PendingTap tap, Customer customer)
        {
            if (_pending != PendingTap.None)
            {
                return;
            }

            _pending = tap;
            _pendingCustomer = customer;
        }

        private void RunPending()
        {
            var tap = _pending;
            var customer = _pendingCustomer;
            _pending = PendingTap.None;
            _pendingCustomer = null;

            switch (tap)
            {
                case PendingTap.Customer:
                    TapCustomer(customer);
                    break;
                case PendingTap.Stove:
                    TapStove();
                    break;
                case PendingTap.Kettle:
                    TapKettle();
                    break;
                case PendingTap.Fryer:
                    TapFryer();
                    break;
            }
        }
    }
}
