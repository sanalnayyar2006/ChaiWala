using System.Collections.Generic;
using ChaiWala.Gameplay.Customers;
using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Recipes;
using ChaiWala.Gameplay.Rush;
using NUnit.Framework;
using UnityEngine;

namespace ChaiWala.Tests.EditMode
{
    public sealed class SnackOrderTests
    {
        private const long ChaiPrice = 10;
        private const long SnackPrice = 12;
        private const long Tip = 2;

        private RushTestContent _content;
        private StageDefinition _stage;
        private RecipeDefinition _chai;
        private RecipeDefinition _samosa;
        private CustomerDefinition _type;
        private CustomerQueue _queue;
        private Stove _stove;
        private Stove _fryer;
        private CoinWallet _wallet;
        private ServiceFlow _flow;

        [SetUp]
        public void SetUp()
        {
            _content = new RushTestContent();
            _stage = _content.Stage(1);
            _chai = _content.Recipe("chai", _stage, ChaiPrice, 3f);
            _samosa = _content.Recipe("samosa", _stage, SnackPrice, 2f, RecipeKind.Snack);
            _type = _content.Customer("office", _stage, 100f, Tip, _chai, _samosa);
            _queue = new CustomerQueue(3);
            _stove = new Stove();
            _fryer = new Stove();
            _wallet = new CoinWallet(0);
            var rules = new FixedBrewRules();
            _flow = new ServiceFlow(
                new ChaiWalaCharacter(Vector2.zero, 1f),
                _stove,
                _fryer,
                new Kettle(rules),
                _queue,
                _wallet,
                new ServiceLayout(Vector2.zero, new Vector2(2f, 0f), Vector2.zero, new Vector2(0f, 2f), new Vector2(0f, -2f)),
                rules);
        }

        [TearDown]
        public void TearDown() => _content.DestroyAll();

        private void Tick(float seconds)
        {
            _queue.Tick(seconds);
            _stove.Tick(seconds);
            _fryer.Tick(seconds);
            _flow.Tick(seconds);
        }

        private Customer Join(RecipeDefinition drink, RecipeDefinition snack)
        {
            var customer = new Customer(_type, drink, snack);
            _queue.TryJoin(customer);
            _flow.TapCustomer(customer);
            Tick(2f);
            return customer;
        }

        [Test]
        public void SnackOnlyOrder_FriedAndServed_PaysSnackPlusTip()
        {
            var customer = Join(null, _samosa);

            _flow.TapStove();
            Assert.AreEqual(ServiceStep.HoldingOrder, _flow.Step, "A snack-only order cannot use the stove.");
            _flow.TapFryer();
            Tick(3f);
            Assert.AreEqual(ServiceStep.Frying, _flow.Step);
            Tick(2.5f);
            _flow.TapFryer();
            Tick(3f);

            Assert.AreEqual(CustomerState.Served, customer.State);
            Assert.AreEqual(SnackPrice + Tip, _wallet.Balance);
        }

        [Test]
        public void DrinkAndSnackOrder_ServedTogetherOnce_PaysBothPlusTip()
        {
            var customer = Join(_chai, _samosa);

            _flow.TapStove();
            Tick(3f);
            Tick(3.5f);
            _flow.TapStove();
            Assert.AreEqual(ServiceStep.HoldingOrder, _flow.Step, "The drink is in hand; the snack is still missing.");
            Assert.IsTrue(_flow.HasDrink);

            _flow.TapFryer();
            Tick(3f);
            Tick(2.5f);
            _flow.TapFryer();
            Assert.AreEqual(ServiceStep.WalkingToServe, _flow.Step);
            Tick(3f);

            Assert.AreEqual(CustomerState.Served, customer.State);
            Assert.AreEqual(ChaiPrice + SnackPrice + Tip, _wallet.Balance);
        }

        [Test]
        public void Customer_WithNeitherDrinkNorSnack_Throws()
        {
            Assert.Throws<System.ArgumentException>(() => new Customer(_type, null, null));
        }

        [Test]
        public void Spawner_OffersDrinkSnackOrBoth_AndOnlyDrinksForTheKettle()
        {
            var random = new FakeRandomSource();
            // Per customer: the type, drink/snack/both (0/1/2), then an index for each item ordered.
            foreach (var value in new[] { 0, 0, 0, 0, 1, 0, 0, 2, 0, 0 })
            {
                random.Ints.Enqueue(value);
            }

            var spawner = new CustomerSpawner(_content.Config(customers: 3, minGap: 0f, maxGap: 0f), random, new[] { _type }, 1);
            var spawned = new List<Customer>();
            spawner.Spawned += spawned.Add;

            spawner.Tick(0.01f);

            Assert.AreEqual(3, spawned.Count);
            Assert.IsNotNull(spawned[0].Order);
            Assert.IsNull(spawned[0].Snack);
            Assert.IsNull(spawned[1].Order);
            Assert.IsNotNull(spawned[1].Snack);
            Assert.IsNotNull(spawned[2].Order);
            Assert.IsNotNull(spawned[2].Snack);
            Assert.IsTrue(spawner.HasSnacks);
            CollectionAssert.AreEqual(new[] { _chai }, spawner.Orders);
        }
    }
}
