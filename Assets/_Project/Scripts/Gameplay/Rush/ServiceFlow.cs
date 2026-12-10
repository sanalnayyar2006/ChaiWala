using System;
using ChaiWala.Gameplay.Economy;

namespace ChaiWala.Gameplay.Rush
{
    public enum ServiceStep
    {
        /// <summary>No order in progress.</summary>
        Idle,

        WalkingToTakeOrder,

        /// <summary>Order taken; waiting for a stove tap.</summary>
        HoldingOrder,

        WalkingToBrew,

        /// <summary>At the stove while it brews or holds a ready cup.</summary>
        Brewing,

        WalkingToServe,
    }

    /// <summary>A tap remembered while the chai wala was busy, run when he is free.</summary>
    public enum PendingTap
    {
        None,
        Customer,
        Stove,
    }

    /// <summary>
    /// The chai wala's job: tap the front customer (walk over, take the order), tap the stove
    /// (walk over, brew), tap the stove when ready (take the cup, walk back, serve for price + tip).
    /// One order at a time. A tap made while walking, or on a stove still brewing, is remembered
    /// (one only) and retried when he arrives or the brew finishes.
    /// </summary>
    public sealed class ServiceFlow
    {
        private readonly ChaiWalaCharacter _character;
        private readonly Stove _stove;
        private readonly CustomerQueue _queue;
        private readonly ICoinWallet _wallet;
        private readonly ServiceLayout _layout;
        private readonly IBrewRules _brewRules;
        private PendingTap _pending;
        private Customer _pendingCustomer;

        public ServiceFlow(ChaiWalaCharacter character, Stove stove, CustomerQueue queue, ICoinWallet wallet, ServiceLayout layout, IBrewRules brewRules)
        {
            _brewRules = brewRules ?? throw new ArgumentNullException(nameof(brewRules));
            _character = character ?? throw new ArgumentNullException(nameof(character));
            _stove = stove ?? throw new ArgumentNullException(nameof(stove));
            _queue = queue ?? throw new ArgumentNullException(nameof(queue));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _layout = layout;
        }

        public ServiceStep Step { get; private set; } = ServiceStep.Idle;

        /// <summary>The customer whose order is in progress, if any.</summary>
        public Customer CurrentCustomer { get; private set; }

        public bool IsBusy => Step != ServiceStep.Idle;

        /// <summary>Raised with the customer and the coins earned (price + tip).</summary>
        public event Action<Customer, long> Served;

        internal PendingTap Pending => _pending;

        internal Customer PendingCustomer => _pendingCustomer;

        /// <summary>Puts the service back into a saved state. The character and stove are restored separately.</summary>
        internal void Restore(ServiceStep step, Customer current, PendingTap pending, Customer pendingCustomer)
        {
            if (step != ServiceStep.Idle && current == null)
            {
                throw new ArgumentException($"Step {step} needs a current customer.", nameof(current));
            }

            Step = step;
            CurrentCustomer = step == ServiceStep.Idle ? null : current;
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
                WalkTo(_layout.Counter, ServiceStep.WalkingToTakeOrder);
            }
        }

        public void TapStove()
        {
            if (_character.IsWalking)
            {
                Remember(PendingTap.Stove, null);
                return;
            }

            if (Step == ServiceStep.HoldingOrder && _stove.State != StoveState.Brewing)
            {
                WalkTo(_layout.Stove, ServiceStep.WalkingToBrew);
            }
            else if (Step == ServiceStep.Brewing)
            {
                if (_stove.State == StoveState.Ready)
                {
                    _stove.TakeCup();
                    WalkTo(_layout.Counter, ServiceStep.WalkingToServe);
                }
                else
                {
                    Remember(PendingTap.Stove, null);
                }
            }
        }

        /// <summary>Call after ticking the stove.</summary>
        public void Tick(float deltaSeconds)
        {
            if (_character.Tick(deltaSeconds))
            {
                OnArrived();
                RunPending();
            }
            else if (Step == ServiceStep.Brewing && _stove.State == StoveState.Ready && _pending == PendingTap.Stove)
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
                        CurrentCustomer = null;
                        Step = ServiceStep.Idle;
                    }

                    break;
                case ServiceStep.WalkingToBrew:
                    BrewOrTakeLeftover();
                    break;
                case ServiceStep.WalkingToServe:
                    Serve();
                    break;
            }
        }

        /// <summary>A waiting cup of the same recipe is taken straight away; otherwise leftovers are thrown away and a new batch starts.</summary>
        private void BrewOrTakeLeftover()
        {
            var order = CurrentCustomer.Order;
            if (_stove.State == StoveState.Ready && _stove.Recipe == order)
            {
                _stove.TakeCup();
                WalkTo(_layout.Counter, ServiceStep.WalkingToServe);
                return;
            }

            if (_stove.State == StoveState.Ready)
            {
                _stove.Discard();
            }

            _stove.StartBrew(order, _brewRules.BrewSeconds(order), _brewRules.CupsPerBrew);
            Step = ServiceStep.Brewing;
        }

        private void Serve()
        {
            var customer = CurrentCustomer;
            var coins = customer.Order.Price + customer.Definition.Tip;
            customer.Serve();
            _queue.RemoveServed(customer);
            _wallet.Add(coins);
            CurrentCustomer = null;
            Step = ServiceStep.Idle;
            Served?.Invoke(customer, coins);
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

            if (tap == PendingTap.Customer)
            {
                TapCustomer(customer);
            }
            else if (tap == PendingTap.Stove)
            {
                TapStove();
            }
        }
    }
}
