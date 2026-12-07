using System;
using System.Collections.Generic;
using ChaiWala.Core.Clock;
using ChaiWala.Core.Randomness;
using ChaiWala.Gameplay.Customers;
using ChaiWala.Gameplay.Economy;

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
    /// One day's rush: starts the clock, spawns customers into the queue, runs the stove and the
    /// chai wala's service, and reports a <see cref="DaySummary"/> when the rush is over and the
    /// last order in progress is done. Call <see cref="Tick"/> every frame.
    /// </summary>
    public sealed class RushSession : IDisposable
    {
        private readonly IGameClock _clock;
        private readonly CustomerSpawner _spawner;
        private int _day;
        private int _served;
        private int _lost;
        private int _missed;
        private long _coinsEarned;

        public RushSession(
            RushConfig config,
            IGameClock clock,
            ICoinWallet wallet,
            IRandomSource random,
            IReadOnlyList<CustomerDefinition> customers,
            int stageNumber,
            ServiceLayout layout)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            Queue = new CustomerQueue(config.QueueCapacity);
            Stove = new Stove();
            Character = new ChaiWalaCharacter(layout.Start, config.WalkSpeed);
            Service = new ServiceFlow(Character, Stove, Queue, wallet, layout);
            _spawner = new CustomerSpawner(config, random, customers, stageNumber);

            _spawner.Spawned += OnSpawned;
            Queue.Left += OnCustomerLeft;
            Service.Served += OnServed;
        }

        public RushPhase Phase { get; private set; } = RushPhase.NotStarted;

        public CustomerQueue Queue { get; }

        public Stove Stove { get; }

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
                Service.Tick(deltaSeconds);
            }

            if (Phase == RushPhase.Closing && !Service.IsBusy)
            {
                Phase = RushPhase.Finished;
                Finished?.Invoke(new DaySummary(_day, _served, _lost, _missed, _coinsEarned));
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
                CustomerMissed?.Invoke(customer);
            }
        }

        private void OnCustomerLeft(Customer customer, CustomerLeaveReason reason) => _lost++;

        private void OnServed(Customer customer, long coins)
        {
            _served++;
            _coinsEarned += coins;
        }

        private void OnDayEnded(int day)
        {
            if (Phase != RushPhase.Open)
            {
                return;
            }

            _spawner.Stop();
            Queue.DismissWaiting();
            Phase = RushPhase.Closing;
        }
    }
}
