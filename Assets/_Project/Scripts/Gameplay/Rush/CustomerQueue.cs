using System;
using System.Collections.Generic;

namespace ChaiWala.Gameplay.Rush
{
    /// <summary>The line at the stall. Index 0 is the front, the only customer whose order can be taken.</summary>
    public sealed class CustomerQueue
    {
        private readonly List<Customer> _customers = new();

        public CustomerQueue(int capacity)
        {
            if (capacity < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), capacity, "Capacity must be 1 or more.");
            }

            Capacity = capacity;
        }

        public int Capacity { get; }

        public IReadOnlyList<Customer> Customers => _customers;

        public Customer Front => _customers.Count > 0 ? _customers[0] : null;

        public bool IsFull => _customers.Count >= Capacity;

        public event Action<Customer> Joined;

        public event Action<Customer, CustomerLeaveReason> Left;

        /// <returns>False if the line is full; the customer walks away.</returns>
        public bool TryJoin(Customer customer)
        {
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer));
            }

            if (IsFull)
            {
                return false;
            }

            _customers.Add(customer);
            Joined?.Invoke(customer);
            return true;
        }

        public void Tick(float deltaSeconds)
        {
            for (var index = _customers.Count - 1; index >= 0; index--)
            {
                var customer = _customers[index];
                if (customer.TickPatience(deltaSeconds))
                {
                    _customers.RemoveAt(index);
                    Left?.Invoke(customer, CustomerLeaveReason.Impatient);
                }
            }
        }

        /// <summary>Sends away everyone whose order has not been taken.</summary>
        public void DismissWaiting()
        {
            for (var index = _customers.Count - 1; index >= 0; index--)
            {
                var customer = _customers[index];
                if (customer.State != CustomerState.Waiting)
                {
                    continue;
                }

                customer.Leave();
                _customers.RemoveAt(index);
                Left?.Invoke(customer, CustomerLeaveReason.Closing);
            }
        }

        /// <summary>Replaces the line with saved customers, front first, without raising events.</summary>
        internal void Restore(IEnumerable<Customer> customers)
        {
            _customers.Clear();
            foreach (var customer in customers)
            {
                if (IsFull)
                {
                    break;
                }

                _customers.Add(customer ?? throw new ArgumentException("Customers cannot contain null.", nameof(customers)));
            }
        }

        internal void RemoveServed(Customer customer)
        {
            if (customer.State != CustomerState.Served || !_customers.Remove(customer))
            {
                throw new InvalidOperationException("Only a served customer in this queue can be removed.");
            }
        }
    }
}
