using ChaiWala.Gameplay.Customers;
using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Recipes;
using ChaiWala.Gameplay.Rush;
using ChaiWala.Gameplay.Tutorial;
using NUnit.Framework;
using UnityEngine;

namespace ChaiWala.Tests.EditMode
{
    public sealed class GuidedTutorialTests
    {
        private RushTestContent _content;
        private CustomerQueue _queue;
        private Stove _stove;
        private ServiceFlow _flow;
        private TutorialProgress _progress;
        private GuidedTutorial _guided;
        private Customer _customer;

        [SetUp]
        public void SetUp()
        {
            _content = new RushTestContent();
            var stage = _content.Stage(1);
            var chai = _content.Recipe("chai", stage, 10, 3f);
            var type = _content.Customer("office", stage, 100f, 0, chai);
            _queue = new CustomerQueue(3);
            _stove = new Stove();
            var rules = new FixedBrewRules();
            _flow = new ServiceFlow(
                new ChaiWalaCharacter(Vector2.zero, 1f),
                _stove,
                new Stove(),
                new Kettle(rules),
                _queue,
                new CoinWallet(0),
                new ServiceLayout(Vector2.zero, new Vector2(2f, 0f), Vector2.zero, new Vector2(0f, 2f), new Vector2(0f, -2f)),
                rules);
            _customer = new Customer(type, chai);
            _queue.TryJoin(_customer);
            _progress = new TutorialProgress();
            _guided = new GuidedTutorial(_progress);
        }

        [TearDown]
        public void TearDown() => _content.DestroyAll();

        private void Run(float seconds)
        {
            _queue.Tick(seconds);
            _stove.Tick(seconds);
            _flow.Tick(seconds);
            _guided.Update(_flow, _queue.Front is { State: CustomerState.Waiting });
        }

        [Test]
        public void Steps_HoldUntilEachTapIsDue_ThenEndAfterTheServe()
        {
            _guided.Begin();
            Run(0f);
            Assert.AreEqual(GuidedStep.TakeOrder, _guided.Step);
            Assert.IsTrue(_guided.IsHolding, "Waits for the tap on the customer.");

            _flow.TapCustomer(_customer);
            Run(0f);
            Assert.IsFalse(_guided.IsHolding, "Walking to take the order is not held.");
            Run(2f);
            Assert.AreEqual(GuidedStep.Brew, _guided.Step);
            Assert.IsTrue(_guided.IsHolding, "Waits for the tap on the stove.");

            _flow.TapStove();
            Run(0f);
            Assert.AreEqual(GuidedStep.Serve, _guided.Step);
            Assert.IsFalse(_guided.IsHolding);
            Run(2f);
            Run(3.5f);
            _flow.TapStove();
            Run(3f);

            Assert.AreEqual(GuidedStep.None, _guided.Step);
            Assert.IsTrue(_progress.GuidedDone);
        }

        [Test]
        public void Skip_EndsTheStepsForGood()
        {
            _guided.Begin();
            var ended = 0;
            _guided.Ended += () => ended++;

            _guided.Skip();
            _guided.Skip();

            Assert.AreEqual(GuidedStep.None, _guided.Step);
            Assert.IsTrue(_progress.GuidedDone);
            Assert.AreEqual(1, ended);
            _guided.Begin();
            Assert.AreEqual(GuidedStep.None, _guided.Step, "A finished tutorial does not restart.");
        }

        [Test]
        public void Progress_RoundTrips_AndIgnoresUnknownTopics()
        {
            _progress.FinishGuided();
            _progress.MarkSeen(TutorialTopic.Snacks);
            var saved = _progress.Capture();
            saved.SeenTopics.Add(999);

            var restored = new TutorialProgress();
            restored.Restore(saved);

            Assert.IsTrue(restored.GuidedDone);
            Assert.IsTrue(restored.HasSeen(TutorialTopic.Snacks));
            Assert.IsFalse(restored.HasSeen(TutorialTopic.Kettle));
        }
    }
}
