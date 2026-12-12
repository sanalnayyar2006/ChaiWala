using System;
using System.Collections.Generic;
using System.Linq;
using ChaiWala.Core.Randomness;
using ChaiWala.Gameplay.Customers;
using ChaiWala.Gameplay.Recipes;

namespace ChaiWala.Gameplay.Rush
{
    /// <summary>
    /// Sends <see cref="RushConfig.CustomersPerRush"/> customers at random gaps. The first arrives
    /// immediately. Each is a random customer type unlocked at the stage. It orders a drink, a snack, or both,
    /// chosen at random from what that type offers and the stage unlocks.
    /// </summary>
    public sealed class CustomerSpawner
    {
        private readonly RushConfig _config;
        private readonly IRandomSource _random;
        private readonly List<(CustomerDefinition Type, List<RecipeDefinition> Drinks, List<RecipeDefinition> Snacks)> _candidates;
        private float _secondsUntilNext;
        private bool _stopped;

        public CustomerSpawner(RushConfig config, IRandomSource random, IEnumerable<CustomerDefinition> customers, int stageNumber)
        {
            _config = config != null ? config : throw new ArgumentNullException(nameof(config));
            _random = random ?? throw new ArgumentNullException(nameof(random));
            if (customers == null)
            {
                throw new ArgumentNullException(nameof(customers));
            }

            _candidates = customers
                .Where(customer => IsUnlocked(customer.RequiredStage, stageNumber))
                .Select(customer => (customer, UnlockedOf(customer, RecipeKind.Drink, stageNumber), UnlockedOf(customer, RecipeKind.Snack, stageNumber)))
                .Where(candidate => candidate.Item2.Count + candidate.Item3.Count > 0)
                .ToList();

            if (_candidates.Count == 0)
            {
                throw new InvalidOperationException($"No customer with an unlocked order is available at stage {stageNumber}.");
            }

            Orders = _candidates.SelectMany(candidate => candidate.Drinks).Distinct().ToList();
            HasSnacks = _candidates.Any(candidate => candidate.Snacks.Count > 0);
        }

        /// <summary>Every drink an arriving customer can order, without repeats.</summary>
        public IReadOnlyList<RecipeDefinition> Orders { get; }

        /// <summary>True if any arriving customer can order a snack, so the stall needs its fryer.</summary>
        public bool HasSnacks { get; }

        public int SpawnedCount { get; private set; }

        public bool IsFinished => _stopped || SpawnedCount >= _config.CustomersPerRush;

        public event Action<Customer> Spawned;

        public void Tick(float deltaSeconds)
        {
            if (IsFinished)
            {
                return;
            }

            _secondsUntilNext -= deltaSeconds;
            while (_secondsUntilNext <= 0f && !IsFinished)
            {
                SpawnedCount++;
                Spawned?.Invoke(CreateCustomer());
                _secondsUntilNext += _random.Range(_config.MinArrivalGapSeconds, _config.MaxArrivalGapSeconds);
            }
        }

        internal float SecondsUntilNext => _secondsUntilNext;

        internal bool IsStopped => _stopped;

        public void Stop() => _stopped = true;

        internal void Restore(int spawnedCount, float secondsUntilNext, bool stopped)
        {
            SpawnedCount = Math.Clamp(spawnedCount, 0, _config.CustomersPerRush);
            _secondsUntilNext = Math.Max(0f, secondsUntilNext);
            _stopped = stopped;
        }

        private Customer CreateCustomer()
        {
            var (type, drinks, snacks) = _candidates[_random.Range(0, _candidates.Count)];
            var wantsDrink = drinks.Count > 0;
            var wantsSnack = snacks.Count > 0;
            if (wantsDrink && wantsSnack)
            {
                // Drink only, snack only or both, equally likely.
                var choice = _random.Range(0, 3);
                wantsDrink = choice != 1;
                wantsSnack = choice != 0;
            }

            return new Customer(
                type,
                wantsDrink ? drinks[_random.Range(0, drinks.Count)] : null,
                wantsSnack ? snacks[_random.Range(0, snacks.Count)] : null);
        }

        private static List<RecipeDefinition> UnlockedOf(CustomerDefinition customer, RecipeKind kind, int stageNumber)
        {
            return customer.Orders.Where(order => order.Kind == kind && IsUnlocked(order.RequiredStage, stageNumber)).ToList();
        }

        private static bool IsUnlocked(Progression.StageDefinition requiredStage, int stageNumber)
        {
            return requiredStage != null && requiredStage.Number <= stageNumber;
        }
    }
}
