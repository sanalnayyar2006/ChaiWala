using System.Collections.Generic;
using ChaiWala.Gameplay.Rush;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    public sealed class CustomerQueueTests
    {
        private RushTestContent _content;
        private ChaiWala.Gameplay.Customers.CustomerDefinition _type;
        private ChaiWala.Gameplay.Recipes.RecipeDefinition _chai;

        [SetUp]
        public void SetUp()
        {
            _content = new RushTestContent();
            var stage = _content.Stage(1);
            _chai = _content.Recipe("chai", stage, 10, 3f);
            _type = _content.Customer("office", stage, 10f, 2, _chai);
        }

        [TearDown]
        public void TearDown() => _content.DestroyAll();

        private Customer NewCustomer() => new(_type, _chai);

        [Test]
        public void TryJoin_RespectsCapacity()
        {
            var queue = new CustomerQueue(2);
            Assert.IsTrue(queue.TryJoin(NewCustomer()));
            Assert.IsTrue(queue.TryJoin(NewCustomer()));
            Assert.IsTrue(queue.IsFull);
            Assert.IsFalse(queue.TryJoin(NewCustomer()));
            Assert.AreEqual(2, queue.Customers.Count);
        }

        [Test]
        public void Front_IsFirstToJoin()
        {
            var queue = new CustomerQueue(3);
            var first = NewCustomer();
            queue.TryJoin(first);
            queue.TryJoin(NewCustomer());
            Assert.AreSame(first, queue.Front);
        }

        [Test]
        public void PatienceRunsOut_CustomerLeavesImpatient()
        {
            var queue = new CustomerQueue(3);
            var customer = NewCustomer();
            queue.TryJoin(customer);
            var reasons = new List<CustomerLeaveReason>();
            queue.Left += (_, reason) => reasons.Add(reason);

            queue.Tick(4f);
            Assert.AreEqual(0.6f, customer.PatienceFraction, 1e-4f);
            queue.Tick(6f);

            CollectionAssert.AreEqual(new[] { CustomerLeaveReason.Impatient }, reasons);
            Assert.AreEqual(CustomerState.Left, customer.State);
            Assert.IsNull(queue.Front);
        }

        [Test]
        public void OrderTaken_PausesPatience()
        {
            var queue = new CustomerQueue(3);
            var customer = NewCustomer();
            queue.TryJoin(customer);
            customer.TakeOrder();

            queue.Tick(100f);

            Assert.AreEqual(CustomerState.OrderTaken, customer.State);
            Assert.AreSame(customer, queue.Front);
        }

        [Test]
        public void DismissWaiting_KeepsOrderInProgress()
        {
            var queue = new CustomerQueue(3);
            var ordered = NewCustomer();
            var waiting = NewCustomer();
            queue.TryJoin(ordered);
            queue.TryJoin(waiting);
            ordered.TakeOrder();
            var reasons = new List<CustomerLeaveReason>();
            queue.Left += (_, reason) => reasons.Add(reason);

            queue.DismissWaiting();

            CollectionAssert.AreEqual(new[] { ordered }, queue.Customers);
            CollectionAssert.AreEqual(new[] { CustomerLeaveReason.Closing }, reasons);
            Assert.AreEqual(CustomerState.Left, waiting.State);
        }
    }
}
