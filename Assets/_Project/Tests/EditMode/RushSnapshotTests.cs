using ChaiWala.Core.Save;
using ChaiWala.Gameplay.Customers;
using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Recipes;
using ChaiWala.Gameplay.Rush;
using ChaiWala.Gameplay.Rush.Snapshots;
using NUnit.Framework;
using UnityEngine;

namespace ChaiWala.Tests.EditMode
{
    public sealed class RushSnapshotTests
    {
        private const float Tolerance = 1e-4f;
        private static readonly ServiceLayout Layout = new(Vector2.zero, Vector2.right, Vector2.left, Vector2.up, Vector2.down);

        private RushTestContent _content;
        private StageDefinition _stage;
        private RecipeDefinition _recipe;
        private CustomerDefinition _type;
        private FakeGameClock _clock;
        private CoinWallet _wallet;

        [SetUp]
        public void SetUp()
        {
            _content = new RushTestContent();
            _stage = _content.Stage(1);
            _recipe = _content.Recipe("chai", _stage, 10, 1f);
            _type = _content.Customer("office", _stage, 5f, 2, _recipe);
            _clock = new FakeGameClock();
            _wallet = new CoinWallet(200);
        }

        [TearDown]
        public void TearDown() => _content.DestroyAll();

        [Test]
        public void Capture_BeforeStart_ReturnsNull()
        {
            using var session = Create(_clock, _wallet);

            Assert.IsNull(session.CaptureSnapshot());
        }

        [Test]
        public void Resume_MidBrew_RestoresStateAndPlaysOn()
        {
            var snapshot = RoundTrip(CaptureMidBrew());
            var clock = RestoredClock(open: true);
            var wallet = new CoinWallet(200);
            using var resumed = Create(clock, wallet);

            resumed.Resume(snapshot, new FakeContentDatabase(_stage, _recipe, _type));

            Assert.AreEqual(RushPhase.Open, resumed.Phase);
            Assert.IsFalse(clock.IsPaused, "An open rush resumes the clock.");
            Assert.AreEqual(3, resumed.Queue.Customers.Count);
            Assert.AreEqual(CustomerState.OrderTaken, resumed.Queue.Front.State);
            Assert.AreEqual(CustomerState.Waiting, resumed.Queue.Customers[1].State);
            Assert.AreEqual(snapshot.Queue[1].PatienceRemaining, resumed.Queue.Customers[1].PatienceRemaining, Tolerance);
            Assert.AreEqual(StoveState.Brewing, resumed.Stove.State);
            Assert.AreEqual(0.5f, resumed.Stove.Progress, Tolerance);
            Assert.AreEqual(ServiceStep.Brewing, resumed.Service.Step);
            Assert.AreSame(resumed.Queue.Front, resumed.Service.CurrentCustomer);
            Assert.AreEqual(Layout.Stove, resumed.Character.Position);

            resumed.Tick(0.6f);
            resumed.TapStove();
            resumed.Tick(0.1f);

            Assert.AreEqual(212, wallet.Balance);
            Assert.AreEqual(2, resumed.Queue.Customers.Count);
        }

        [Test]
        public void Resume_KeepsSpawnerAndCounters()
        {
            var original = CaptureMidBrew();
            original.Served = 4;
            original.CoinsEarned = 48;
            original.RatingSum = 18f;
            original.RatingCount = 4;
            var snapshot = RoundTrip(original);
            using var resumed = Create(RestoredClock(open: true), new CoinWallet(0));

            resumed.Resume(snapshot, new FakeContentDatabase(_stage, _recipe, _type));
            var recaptured = resumed.CaptureSnapshot();

            Assert.AreEqual(3, recaptured.SpawnedCount);
            Assert.AreEqual(4, recaptured.Served);
            Assert.AreEqual(48, recaptured.CoinsEarned);
            Assert.AreEqual(18f, recaptured.RatingSum, Tolerance);
            Assert.AreEqual(4, recaptured.RatingCount);
        }

        [Test]
        public void Resume_CustomerMissingFromContent_DropsTheOrderAndItsBrew()
        {
            var snapshot = RoundTrip(CaptureMidBrew());
            using var resumed = Create(RestoredClock(open: true), new CoinWallet(0));

            resumed.Resume(snapshot, new FakeContentDatabase(_stage, _recipe));

            Assert.AreEqual(0, resumed.Queue.Customers.Count);
            Assert.AreEqual(ServiceStep.Idle, resumed.Service.Step);
            Assert.AreEqual(StoveState.Empty, resumed.Stove.State, "The cup belonged to the dropped order.");
        }

        [Test]
        public void Resume_KeepsKettleAndFillInProgress()
        {
            using var session = Create(_clock, _wallet, kettleCapacity: 3);
            session.Start();
            session.Tick(0.01f);
            Assert.IsTrue(session.TryStartFill(_recipe));
            session.Tick(0.1f);
            session.Tick(1f);
            session.TapKettle();
            session.Tick(0.1f);
            Assert.AreEqual(1, session.Kettle.Cups);
            Assert.IsTrue(session.TryStartFill(_recipe));
            session.Tick(0.1f);
            session.Tick(0.5f);
            var snapshot = RoundTrip(session.CaptureSnapshot());

            using var resumed = Create(RestoredClock(open: true), new CoinWallet(0), kettleCapacity: 3);
            resumed.Resume(snapshot, new FakeContentDatabase(_stage, _recipe, _type));

            Assert.AreEqual(1, resumed.Kettle.Cups);
            Assert.AreSame(_recipe, resumed.Kettle.Recipe);
            Assert.AreEqual(ServiceStep.Brewing, resumed.Service.Step);
            Assert.AreSame(_recipe, resumed.Service.FillRecipe);
            Assert.AreEqual(StoveState.Brewing, resumed.Stove.State);

            resumed.Tick(0.6f);
            resumed.TapKettle();
            resumed.Tick(0.1f);
            Assert.AreEqual(2, resumed.Kettle.Cups);
        }

        [Test]
        public void Resume_Closing_FinishesWithSavedCounts()
        {
            using var session = Create(_clock, _wallet);
            session.Start();
            session.Tick(0.01f);
            _clock.EndDay();
            var snapshot = RoundTrip(session.CaptureSnapshot());
            using var resumed = Create(RestoredClock(open: false), new CoinWallet(0));
            DaySummary? summary = null;
            resumed.Finished += result => summary = result;

            resumed.Resume(snapshot, new FakeContentDatabase(_stage, _recipe, _type));
            resumed.Tick(0.01f);

            Assert.AreEqual(RushPhase.Finished, resumed.Phase);
            Assert.IsTrue(summary.HasValue);
            Assert.AreEqual(3, summary.Value.Lost);
            Assert.AreEqual(1, summary.Value.Day);
        }

        [Test]
        public void Resume_AfterStart_Throws()
        {
            var snapshot = CaptureMidBrew();
            using var session = Create(new FakeGameClock(), new CoinWallet(0));
            session.Start();

            Assert.Throws<System.InvalidOperationException>(
                () => session.Resume(snapshot, new FakeContentDatabase(_stage, _recipe, _type)));
        }

        /// <summary>Three customers in line; the front one's chai is half brewed.</summary>
        private RushSnapshot CaptureMidBrew()
        {
            using var session = Create(_clock, _wallet);
            session.Start();
            session.Tick(0.01f);
            session.TapCustomer(session.Queue.Front);
            session.Tick(0.1f);
            session.TapStove();
            session.Tick(0.1f);
            session.Tick(0.5f);
            return session.CaptureSnapshot();
        }

        private RushSession Create(FakeGameClock clock, CoinWallet wallet, int kettleCapacity = 1)
        {
            return new RushSession(
                _content.Config(3, 0f, 0f, 3, walkSpeed: 100f),
                clock,
                wallet,
                new FakeRandomSource(),
                new[] { _type },
                1,
                Layout,
                new FixedBrewRules { KettleCapacity = kettleCapacity },
                _content.Reputation());
        }

        private static FakeGameClock RestoredClock(bool open)
        {
            var clock = new FakeGameClock();
            clock.Restore(1, open ? 9f : 10f, open);
            if (open)
            {
                clock.Pause();
            }

            return clock;
        }

        private static RushSnapshot RoundTrip(RushSnapshot snapshot)
        {
            var serializer = new JsonSaveSerializer();
            return serializer.Deserialize<RushSnapshot>(serializer.Serialize(snapshot));
        }
    }
}
