using System;
using ChaiWala.Gameplay.Customers;
using ChaiWala.Gameplay.Recipes;

namespace ChaiWala.Gameplay.Rush
{
    /// <summary>One customer during a rush. Their order is decided on arrival and revealed when taken.</summary>
    public sealed class Customer
    {
        public Customer(CustomerDefinition definition, RecipeDefinition order)
        {
            Definition = definition != null ? definition : throw new ArgumentNullException(nameof(definition));
            Order = order != null ? order : throw new ArgumentNullException(nameof(order));
            PatienceRemaining = definition.PatienceSeconds;
        }

        /// <summary>Recreates a saved customer. Patience is clamped to the customer type's range.</summary>
        internal Customer(CustomerDefinition definition, RecipeDefinition order, CustomerState state, float patienceRemaining)
            : this(definition, order)
        {
            State = state;
            PatienceRemaining = Math.Clamp(patienceRemaining, 0f, definition.PatienceSeconds);
        }

        public CustomerDefinition Definition { get; }

        public RecipeDefinition Order { get; }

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
