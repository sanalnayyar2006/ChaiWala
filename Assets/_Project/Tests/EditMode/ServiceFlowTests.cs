using ChaiWala.Gameplay.Customers;
using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Recipes;
using ChaiWala.Gameplay.Rush;
using NUnit.Framework;
using UnityEngine;

namespace ChaiWala.Tests.EditMode
{
    /// <summary>Layout: start (0,0), counter (2,0), stove (0,0). Walk speed 1 unit/s, brew 3 s.</summary>
    public sealed class ServiceFlowTests
    {
        private RushTestContent _content;
        private RecipeDefinition _chai;
        private CustomerDefinition _type;
        private CustomerQueue _queue;
        private Stove _stove;
        private ChaiWalaCharacter _character;
        private CoinWallet _wallet;
        private ServiceFlow _flow;
        private FixedBrewRules _brewRules;

        [SetUp]
        public void SetUp()
        {
            _content = new RushTestContent();
            var stage = _content.Stage(1);
            _chai = _content.Recipe("chai", stage, 10, 3f);
            _type = _content.Customer("office", stage, 100f, 2, _chai);
            _queue = new CustomerQueue(3);
            _stove = new Stove();
            _character = new ChaiWalaCharacter(Vector2.zero, 1f);
            _wallet = new CoinWallet(0);
            _brewRules = new FixedBrewRules();
            _flow = new ServiceFlow(_character, _stove, _queue, _wallet, new ServiceLayout(Vector2.zero, new Vector2(2f, 0f), Vector2.zero), _brewRules);
        }

        [TearDown]
        public void TearDown() => _content.DestroyAll();

        private Customer Join()
        {
            var customer = new Customer(_type, _chai);
            _queue.TryJoin(customer);
            return customer;
        }

        private void Tick(float seconds)
        {
            _queue.Tick(seconds);
            _stove.Tick(seconds);
            _flow.Tick(seconds);
        }

        [Test]
        public void FullFlow_OrderBrewServe_EarnsPricePlusTip()
        {
            var customer = Join();
            long earned = 0;
            _flow.Served += (_, coins) => earned = coins;

            _flow.TapCustomer(customer);
            Assert.AreEqual(ServiceStep.WalkingToTakeOrder, _flow.Step);
            Tick(2f);
            Assert.AreEqual(ServiceStep.HoldingOrder, _flow.Step);
            Assert.AreEqual(CustomerState.OrderTaken, customer.State);

            _flow.TapStove();
            Tick(2f);
            Assert.AreEqual(ServiceStep.Brewing, _flow.Step);
            Assert.AreEqual(StoveState.Brewing, _stove.State);

            Tick(3f);
            _flow.TapStove();
            Assert.AreEqual(ServiceStep.WalkingToServe, _flow.Step);
            Tick(2f);

            Assert.AreEqual(ServiceStep.Idle, _flow.Step);
            Assert.AreEqual(CustomerState.Served, customer.State);
            Assert.AreEqual(12, earned);
            Assert.AreEqual(12, _wallet.Balance);
            Assert.IsNull(_queue.Front);
        }

        [Test]
        public void LeftoverCup_ServesNextSameOrderWithoutBrewing()
        {
            _brewRules.CupsPerBrew = 2;
            ServeFront(Join());
            Assert.AreEqual(StoveState.Ready, _stove.State);
            Assert.AreEqual(1, _stove.Cups);
            var second = Join();

            _flow.TapCustomer(second);
            Tick(2f);
            _flow.TapStove();
            Tick(2f);

            Assert.AreEqual(ServiceStep.WalkingToServe, _flow.Step, "Took the waiting cup instead of brewing.");
            Assert.AreEqual(StoveState.Empty, _stove.State);
            Tick(2f);
            Assert.AreEqual(CustomerState.Served, second.State);
        }

        [Test]
        public void LeftoverOfOtherRecipe_IsThrownAwayAndANewBatchBrews()
        {
            _brewRules.CupsPerBrew = 2;
            ServeFront(Join());
            var masala = _content.Recipe("masala", _content.Stage(1), 15, 3f);
            var other = new Customer(_type, masala);
            _queue.TryJoin(other);

            _flow.TapCustomer(other);
            Tick(2f);
            _flow.TapStove();
            Tick(2f);

            Assert.AreEqual(ServiceStep.Brewing, _flow.Step);
            Assert.AreSame(masala, _stove.Recipe);
            Assert.AreEqual(2, _stove.Cups);
        }

        private void ServeFront(Customer customer)
        {
            _flow.TapCustomer(customer);
            Tick(2f);
            _flow.TapStove();
            Tick(2f);
            Tick(3f);
            _flow.TapStove();
            Tick(2f);
        }

        [Test]
        public void OnlyFrontCustomer_CanBeTapped()
        {
            Join();
            var second = Join();

            _flow.TapCustomer(second);

            Assert.AreEqual(ServiceStep.Idle, _flow.Step);
        }

        [Test]
        public void StoveTap_WithoutOrder_IsIgnored()
        {
            _flow.TapStove();
            Assert.AreEqual(ServiceStep.Idle, _flow.Step);
        }

        [Test]
        public void TapWhileWalking_IsRememberedAndRunOnArrival()
        {
            var customer = Join();
            _flow.TapCustomer(customer);
            _flow.TapStove();

            Tick(2f);

            Assert.AreEqual(ServiceStep.WalkingToBrew, _flow.Step);
        }

        [Test]
        public void StoveTapWhileBrewing_CollectsWhenReady()
        {
            var customer = Join();
            _flow.TapCustomer(customer);
            Tick(2f);
            _flow.TapStove();
            Tick(2f);

            _flow.TapStove();
            Tick(1f);
            Assert.AreEqual(ServiceStep.Brewing, _flow.Step);
            Tick(2f);

            Assert.AreEqual(ServiceStep.WalkingToServe, _flow.Step);
        }

        [Test]
        public void OnlyOneTap_IsRemembered()
        {
            var customer = Join();
            _flow.TapCustomer(customer);
            _flow.TapCustomer(customer);
            _flow.TapStove();

            Tick(2f);

            Assert.AreEqual(ServiceStep.HoldingOrder, _flow.Step);
        }

        [Test]
        public void CustomerLeavesBeforeArrival_OrderIsCancelled()
        {
            var customer = Join();
            _flow.TapCustomer(customer);
            _queue.DismissWaiting();

            Tick(2f);

            Assert.AreEqual(ServiceStep.Idle, _flow.Step);
            Assert.IsNull(_flow.CurrentCustomer);
        }

        [Test]
        public void NextOrder_OnlyAfterServing()
        {
            var first = Join();
            var second = Join();
            _flow.TapCustomer(first);
            Tick(2f);

            _flow.TapCustomer(second);

            Assert.AreEqual(ServiceStep.HoldingOrder, _flow.Step);
            Assert.AreSame(first, _flow.CurrentCustomer);
        }
    }
}
