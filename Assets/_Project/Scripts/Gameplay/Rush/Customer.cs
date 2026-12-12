using System;
using ChaiWala.Gameplay.Customers;
using ChaiWala.Gameplay.Recipes;

namespace ChaiWala.Gameplay.Rush
{
    /// <summary>One customer during a rush. Their order is decided on arrival and revealed when taken.</summary>
    public sealed class Customer
    {
        /// <param name="order">The drink, or null for a snack-only order.</param>
        /// <param name="snack">The snack, or null for a drink-only order. At least one is needed.</param>
        public Customer(CustomerDefinition definition, RecipeDefinition order, RecipeDefinition snack = null)
        {
            Definition = definition != null ? definition : throw new ArgumentNullException(nameof(definition));
            if (order == null && snack == null)
            {
                throw new ArgumentException("A customer must order a drink or a snack.", nameof(order));
            }

            Order = order;
            Snack = snack;
            PatienceRemaining = definition.PatienceSeconds;
        }

        /// <summary>Recreates a saved customer. Patience is clamped to the customer type's range.</summary>
        internal Customer(CustomerDefinition definition, RecipeDefinition order, RecipeDefinition snack, CustomerState state, float patienceRemaining)
            : this(definition, order, snack)
        {
            State = state;
            PatienceRemaining = Math.Clamp(patienceRemaining, 0f, definition.PatienceSeconds);
        }

        public CustomerDefinition Definition { get; }

        /// <summary>The drink ordered, or null if they want only a snack.</summary>
        public RecipeDefinition Order { get; }

        /// <summary>The snack ordered, or null if they want only a drink.</summary>
        public RecipeDefinition Snack { get; }

        /// <summary>Coins the order costs, without the tip.</summary>
        public long Price => (Order != null ? Order.Price : 0L) + (Snack != null ? Snack.Price : 0L);

        public CustomerState State { get; private set; } = CustomerState.Waiting;

        public float PatienceRemaining { get; private set; }

        /// <summary>1 = full patience, 0 = about to leave.</summary>
        public float PatienceFraction => PatienceRemaining / Definition.PatienceSeconds;

        /// <returns>True if patience ran out on this tick and the customer left.</returns>
        internal bool TickPatience(float deltaSeconds)
        {
            if (State != CustomerState.Waiting || deltaSeconds <= 0f)
            {
                return false;
            }

            PatienceRemaining = Math.Max(0f, PatienceRemaining - deltaSeconds);
            if (PatienceRemaining > 0f)
            {
                return false;
            }

            State = CustomerState.Left;
            return true;
        }

        internal void TakeOrder() => Transition(CustomerState.Waiting, CustomerState.OrderTaken);

        internal void Serve() => Transition(CustomerState.OrderTaken, CustomerState.Served);

        internal void Leave() => Transition(CustomerState.Waiting, CustomerState.Left);

        private void Transition(CustomerState from, CustomerState to)
        {
            if (State != from)
            {
                throw new InvalidOperationException($"Customer is {State}, expected {from}.");
            }

            State = to;
        }
    }
}
