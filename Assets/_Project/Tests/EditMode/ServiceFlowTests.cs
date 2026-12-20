using ChaiWala.Gameplay.Customers;
using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Recipes;
using ChaiWala.Gameplay.Rush;
using NUnit.Framework;
using UnityEngine;

namespace ChaiWala.Tests.EditMode
{
    /// <summary>Layout: start (0,0), counter (2,0), stove (0,0), kettle (0,2). Walk speed 1 unit/s, brew 3 s.</summary>
    public sealed class ServiceFlowTests
    {
        private RushTestContent _content;
        private RecipeDefinition _chai;
        private CustomerDefinition _type;
        private CustomerQueue _queue;
        private Stove _stove;
        private Kettle _kettle;
        private ChaiWalaCharacter _character;
        private CoinWallet _wallet;
        private Stove _fryer;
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
            _fryer = new Stove();
            _character = new ChaiWalaCharacter(Vector2.zero, 1f);
            _wallet = new CoinWallet(0);
            _brewRules = new FixedBrewRules();
            _kettle = new Kettle(_brewRules);
            _flow = new ServiceFlow(
                _character,
                _stove,
                _fryer,
                _kettle,
                _queue,
                _wallet,
                new ServiceLayout(Vector2.zero, new Vector2(2f, 0f), Vector2.zero, new Vector2(0f, 2f), new Vector2(0f, -2f)),
                _brewRules);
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
            _fryer.Tick(seconds);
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
        public void OrderTakenBelowTipPatience_EarnsPriceOnly()
        {
            var customer = Join();
            long earned = 0;
            _flow.Served += (_, coins) => earned = coins;
            Tick(60f);

            _flow.TapCustomer(customer);
            Tick(2f);
            _flow.TapStove();
            Tick(2f);
            Tick(3f);
            _flow.TapStove();
            Tick(2f);

            Assert.AreEqual(CustomerState.Served, customer.State);
            Assert.AreEqual(10, earned, "Order taken with under half patience left: no tip.");
        }

        [Test]
        public void OrderBrew_MakesOneCup_StoveEmptyAfterServing()
        {
            _brewRules.KettleCapacity = 5;

            ServeFront(Join());

            Assert.AreEqual(StoveState.Empty, _stove.State);
            Assert.IsTrue(_kettle.IsEmpty);
        }

        [Test]
        public void StoveTap_WithoutOrder_AsksForFillRecipe()
        {
            var asked = 0;
            _flow.FillRecipeRequested += () => asked++;

            _flow.TapStove();

            Assert.AreEqual(1, asked);
            Assert.AreEqual(ServiceStep.Idle, _flow.Step);
        }

        [Test]
        public void StoveTap_WithoutOrder_KettleFull_DoesNotAsk()
        {
            Fill(_chai);
            var asked = 0;
            _flow.FillRecipeRequested += () => asked++;

            _flow.TapStove();

            Assert.AreEqual(0, asked);
        }

        [Test]
        public void Fill_BrewsOneCup_ThenKettleTapPoursIt()
        {
            _brewRules.KettleCapacity = 3;

            Assert.IsTrue(_flow.TryStartFill(_chai));
            Assert.AreEqual(ServiceStep.WalkingToBrew, _flow.Step);
            Tick(0.01f);
            Assert.AreEqual(ServiceStep.Brewing, _flow.Step);
            Assert.AreSame(_chai, _flow.FillRecipe);

            _flow.TapKettle();
            Assert.AreEqual(ServiceStep.Brewing, _flow.Step, "Still brewing: the tap waits.");
            Tick(3f);
            Assert.AreEqual(ServiceStep.WalkingToPour, _flow.Step, "Remembered kettle tap runs when the cup is ready.");
            Assert.AreEqual(StoveState.Empty, _stove.State);
            Tick(2f);

            Assert.AreEqual(ServiceStep.Idle, _flow.Step);
            Assert.IsNull(_flow.FillRecipe);
            Assert.AreEqual(1, _kettle.Cups);
            Assert.AreSame(_chai, _kettle.Recipe);
        }

        [Test]
        public void StoveTap_DuringFill_DoesNotPour()
        {
            _flow.TryStartFill(_chai);
            Tick(0.01f);
            Tick(3f);

            _flow.TapStove();

            Assert.AreEqual(ServiceStep.Brewing, _flow.Step);
            Assert.AreEqual(StoveState.Ready, _stove.State);
        }

        [Test]
        public void KettleCup_ServesMatchingOrderWithoutBrewing()
        {
            Fill(_chai);
            var customer = Join();
            _flow.TapCustomer(customer);
            Tick(3f);

            _flow.TapKettle();
            Assert.AreEqual(ServiceStep.WalkingToKettle, _flow.Step);
            Tick(3f);
            Assert.AreEqual(ServiceStep.WalkingToServe, _flow.Step);
            Assert.IsTrue(_kettle.IsEmpty);
            Assert.AreEqual(StoveState.Empty, _stove.State);
            Tick(3f);

            Assert.AreEqual(CustomerState.Served, customer.State);
            Assert.AreEqual(12, _wallet.Balance);
        }

        [Test]
        public void KettleTap_WithOtherRecipeInside_IsIgnored()
        {
            var masala = _content.Recipe("masala", _content.Stage(1), 15, 3f);
            Fill(masala);
            var customer = Join();
            _flow.TapCustomer(customer);
            Tick(3f);

            _flow.TapKettle();

            Assert.AreEqual(ServiceStep.HoldingOrder, _flow.Step);
        }

        [Test]
        public void TryStartFill_RefusesOtherRecipeOrFullKettle()
        {
            _brewRules.KettleCapacity = 2;
            var masala = _content.Recipe("masala", _content.Stage(1), 15, 3f);
            Fill(_chai);

            Assert.IsFalse(_flow.TryStartFill(masala), "Holds a different recipe.");
            Fill(_chai);
            Assert.AreEqual(2, _kettle.Cups);
            Assert.IsFalse(_flow.TryStartFill(_chai), "Full.");
            Assert.AreEqual(ServiceStep.Idle, _flow.Step);
        }

        [Test]
        public void TryStartFill_WhileHoldingOrder_IsRefused()
        {
            _flow.TapCustomer(Join());
            Tick(2f);

            Assert.IsFalse(_flow.TryStartFill(_chai));
            Assert.AreEqual(ServiceStep.HoldingOrder, _flow.Step);
        }

        [Test]
        public void KettleTap_WhenIdleWithCups_AsksToEmpty()
        {
            var asked = 0;
            _flow.EmptyKettleRequested += () => asked++;
            _flow.TapKettle();
            Assert.AreEqual(0, asked, "Nothing to empty.");

            Fill(_chai);
            _flow.TapKettle();

            Assert.AreEqual(1, asked);
            Assert.IsTrue(_flow.TryEmptyKettle());
            Assert.IsTrue(_kettle.IsEmpty);
        }

        [Test]
        public void TryEmptyKettle_WhileBusy_IsRefused()
        {
            Fill(_chai);
            _flow.TapCustomer(Join());

            Assert.IsFalse(_flow.TryEmptyKettle());
            Assert.AreEqual(1, _kettle.Cups);
        }

        /// <summary>Brews one cup of <paramref name="recipe"/> and pours it into the kettle; ends idle at the kettle.</summary>
        private void Fill(RecipeDefinition recipe)
        {
            Assert.IsTrue(_flow.TryStartFill(recipe));
            Tick(3f);
            Tick(3f);
            _flow.TapKettle();
            Tick(3f);
            Assert.AreEqual(ServiceStep.Idle, _flow.Step);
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

        [Test]
        public void WithHelper_TappingCustomer_TakesTheOrderWithoutWalking()
        {
            _brewRules.HasOrderHelper = true;
            _brewRules.HelperOrderSeconds = 1f;
            var customer = Join();

            _flow.TapCustomer(customer);
            Assert.AreEqual(ServiceStep.HelperTakingOrder, _flow.Step);
            Assert.IsFalse(_character.IsWalking);
            Tick(0.5f);
            Assert.AreEqual(CustomerState.Waiting, customer.State);
            Tick(0.6f);

            Assert.AreEqual(CustomerState.OrderTaken, customer.State);
            Assert.AreEqual(ServiceStep.HoldingOrder, _flow.Step);
        }
    }
}
