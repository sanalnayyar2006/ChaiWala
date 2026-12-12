using ChaiWala.Gameplay.Customers;
using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Rush;
using NUnit.Framework;
using UnityEngine;

namespace ChaiWala.Tests.EditMode
{
    public sealed class RushSessionTests
    {
        private RushTestContent _content;
        private FakeGameClock _clock;
        private CoinWallet _wallet;
        private CustomerDefinition _type;

        [SetUp]
        public void SetUp()
        {
            _content = new RushTestContent();
            var stage = _content.Stage(1);
            _type = _content.Customer("office", stage, 5f, 2, _content.Recipe("chai", stage, 10, 1f));
            _clock = new FakeGameClock();
            _wallet = new CoinWallet(200);
        }

        [TearDown]
        public void TearDown() => _content.DestroyAll();

        private RushSession Create(int customers, float gap, int capacity)
        {
            return new RushSession(
                _content.Config(customers, gap, gap, capacity, walkSpeed: 100f),
                _clock,
                _wallet,
                new FakeRandomSource(),
                new[] { _type },
                1,
                new ServiceLayout(Vector2.zero, Vector2.right, Vector2.left, Vector2.up, Vector2.down),
                new FixedBrewRules(),
                _content.Reputation());
        }

        [Test]
        public void Start_StartsClockDay()
        {
            using var session = Create(1, 1f, 3);
            session.Start();
            Assert.AreEqual(RushPhase.Open, session.Phase);
            Assert.AreEqual(1, _clock.Day);
            Assert.IsTrue(_clock.IsDayActive);
        }

        [Test]
        public void FullQueue_CountsMissed()
        {
            using var session = Create(3, 0f, 1);
            var missed = 0;
            session.CustomerMissed += _ => missed++;
            session.Start();

            session.Tick(0.01f);

            Assert.AreEqual(1, session.Queue.Customers.Count);
            Assert.AreEqual(2, missed);
        }

        [Test]
        public void DayEnd_FinishesOrderInProgress_ThenReportsSummary()
        {
            using var session = Create(3, 0f, 3);
            DaySummary? summary = null;
            session.Finished += result => summary = result;
            session.Start();
            session.Tick(0.01f);

            session.TapCustomer(session.Queue.Front);
            session.Tick(0.1f);
            session.TapStove();
            session.Tick(0.1f);
            _clock.EndDay();

            Assert.AreEqual(RushPhase.Closing, session.Phase);
            Assert.AreEqual(1, session.Queue.Customers.Count);

            session.Tick(1f);
            session.TapStove();
            session.Tick(0.1f);
            session.Tick(0.01f);

            Assert.AreEqual(RushPhase.Finished, session.Phase);
            Assert.IsTrue(summary.HasValue);
            Assert.AreEqual(1, summary.Value.Day);
            Assert.AreEqual(1, summary.Value.Served);
            Assert.AreEqual(2, summary.Value.Lost);
            Assert.AreEqual(0, summary.Value.Missed);
            Assert.AreEqual(12, summary.Value.CoinsEarned);
            Assert.AreEqual(212, _wallet.Balance);
            Assert.AreEqual(3, summary.Value.RatedCustomers);
            Assert.AreEqual((5f + 1f + 1f) / 3f, summary.Value.Rating, 1e-4f, "Quick serve 5, two left at closing 1 each.");
        }

        [Test]
        public void SlowerServe_RatesLower()
        {
            using var session = Create(1, 0f, 3);
            DaySummary? summary = null;
            session.Finished += result => summary = result;
            session.Start();
            session.Tick(0.01f);
            session.Tick(2f);

            session.TapCustomer(session.Queue.Front);
            session.Tick(0.1f);
            session.TapStove();
            session.Tick(0.1f);
            session.Tick(1f);
            session.TapStove();
            session.Tick(0.1f);
            _clock.EndDay();
            session.Tick(0.01f);

            Assert.AreEqual(1, summary.Value.RatedCustomers);
            Assert.AreEqual(4f, summary.Value.Rating, 1e-4f, "About 58% patience left when the order was taken.");
        }

        [Test]
        public void WalkedPastAndLeftWaiting_RateLowest()
        {
            using var session = Create(2, 0f, 1);
            DaySummary? summary = null;
            session.Finished += result => summary = result;
            session.Start();
            session.Tick(0.01f);
            _clock.EndDay();
            session.Tick(0.01f);

            Assert.AreEqual(2, summary.Value.RatedCustomers);
            Assert.AreEqual(1.5f, summary.Value.Rating, 1e-4f, "Walked past 2, dismissed at closing 1.");
        }

        [Test]
        public void NoCustomers_RatesNothing()
        {
            using var session = Create(1, 100f, 3);
            DaySummary? summary = null;
            session.Finished += result => summary = result;
            session.Start();
            _clock.EndDay();
            session.Tick(0.01f);

            Assert.AreEqual(0, summary.Value.RatedCustomers);
        }

        [Test]
        public void DayEnd_WithNothingInProgress_FinishesNextTick()
        {
            using var session = Create(1, 0f, 3);
            var finished = false;
            session.Finished += _ => finished = true;
            session.Start();
            session.Tick(0.01f);

            _clock.EndDay();
            session.Tick(0.01f);

            Assert.IsTrue(finished);
        }

        [Test]
        public void ImpatientCustomer_CountsLost()
        {
            using var session = Create(1, 0f, 3);
            DaySummary? summary = null;
            session.Finished += result => summary = result;
            session.Start();
            session.Tick(0.01f);
            session.Tick(6f);

            _clock.EndDay();
            session.Tick(0.01f);

            Assert.AreEqual(1, summary.Value.Lost);
        }

        [Test]
        public void TapsBeforeStart_AreIgnored()
        {
            using var session = Create(1, 0f, 3);
            session.TapStove();
            Assert.AreEqual(ServiceStep.Idle, session.Service.Step);
        }
    }
}
