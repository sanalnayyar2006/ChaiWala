using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Equipment;
using ChaiWala.Gameplay.Progress;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Reputation;
using ChaiWala.Gameplay.Rush;
using ChaiWala.Gameplay.Staff;
using ChaiWala.Gameplay.Rush.Snapshots;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace ChaiWala.Tests.EditMode
{
    public sealed class ProgressServiceTests
    {
        private RushTestContent _content;
        private StageDefinition _stage1;
        private StageDefinition _stage2;
        private EconomyConfig _economy;
        private FakeSaveService _save;
        private ProgressStore _store;

        [SetUp]
        public void SetUp()
        {
            _content = new RushTestContent();
            _stage2 = _content.Stage(2);
            _stage1 = _content.Stage(1);
            _economy = ScriptableObject.CreateInstance<EconomyConfig>();
            SerializedTestUtility.Set(_economy, "_startingCoins", p => p.longValue = 200);
            _save = new FakeSaveService();
            _store = new ProgressStore(_save, new FakeContentDatabase(_stage2, _stage1), _economy);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_economy);
            _content.DestroyAll();
        }

        private EquipmentInventory Inventory() => new(new FakeContentDatabase());

        private ReputationService Reputation() => new(_content.Reputation());

        private StaffRoster Staff() => new(new FakeContentDatabase(), new CoinWallet(0), () => _stage1);

        private StageProgression Stages() => new(new FakeContentDatabase(_stage2, _stage1), new CoinWallet(0), Reputation());

        [Test]
        public void Load_NothingSaved_StartsNewGame()
        {
            var data = _store.Load();

            Assert.AreEqual(200, data.Coins);
            Assert.AreEqual(0, data.Day);
            Assert.AreEqual(_stage1.Id, data.StageId);
            Assert.IsNull(data.Rush);
        }

        [Test]
        public void Save_ThenLoad_RoundTripsProgressAndRush()
        {
            var clock = new FakeGameClock();
            var wallet = new CoinWallet(350);
            var service = new ProgressService(_store, _store.Load(), wallet, clock, Inventory(), Reputation(), Stages(), Staff(), () => System.DateTime.UtcNow, new ChaiWala.Gameplay.Tutorial.TutorialProgress());
            clock.Restore(3, 9.25f, true);

            service.Save(new RushSnapshot { Phase = RushPhase.Open, Served = 2 });
            var loaded = _store.Load();

            Assert.AreEqual(350, loaded.Coins);
            Assert.AreEqual(3, loaded.Day);
            Assert.AreEqual(9.25f, loaded.TimeOfDayHours, 1e-4f);
            Assert.AreEqual(_stage1.Id, loaded.StageId);
            Assert.AreEqual(2, loaded.Rush.Served);
        }

        [Test]
        public void AdvancedStage_IsSaved()
        {
            var wallet = new CoinWallet(0);
            var stages = new StageProgression(new FakeContentDatabase(_stage2, _stage1), wallet, Reputation());
            var service = new ProgressService(_store, _store.Load(), wallet, new FakeGameClock(), Inventory(), Reputation(), stages, Staff(), () => System.DateTime.UtcNow, new ChaiWala.Gameplay.Tutorial.TutorialProgress());

            Assert.IsTrue(stages.TryAdvance());
            service.Save(null);

            Assert.AreEqual(_stage2.Id, _store.Load().StageId);
        }

        [Test]
        public void Reputation_IsRestoredAndSaved()
        {
            var reputation = Reputation();
            var data = new ProgressData { Day = 2, ReputationDays = new() { 4f, 5f } };
            var service = new ProgressService(_store, data, new CoinWallet(0), new FakeGameClock(), Inventory(), reputation, Stages(), Staff(), () => System.DateTime.UtcNow, new ChaiWala.Gameplay.Tutorial.TutorialProgress());

            Assert.AreEqual(4.5f, reputation.Stars, 1e-4f);
            reputation.RecordDay(3f, 5);
            service.Save(null);

            CollectionAssert.AreEqual(new[] { 4f, 5f, 3f }, _store.Load().ReputationDays);
        }

        [Test]
        public void Constructor_OpenRush_RestoresClockPaused()
        {
            var clock = new FakeGameClock();
            var data = new ProgressData { Day = 4, TimeOfDayHours = 9f, StageId = _stage2.Id, Rush = new RushSnapshot { Phase = RushPhase.Open } };

            var stages = Stages();

            new ProgressService(_store, data, new CoinWallet(0), clock, Inventory(), Reputation(), stages, Staff(), () => System.DateTime.UtcNow, new ChaiWala.Gameplay.Tutorial.TutorialProgress());

            Assert.AreEqual(4, clock.Day);
            Assert.IsTrue(clock.IsDayActive);
            Assert.IsTrue(clock.IsPaused);
            Assert.AreSame(_stage2, stages.Current);
        }

        [Test]
        public void Constructor_BetweenDays_RestoresInactiveDay()
        {
            var clock = new FakeGameClock();

            new ProgressService(_store, new ProgressData { Day = 2 }, new CoinWallet(0), clock, Inventory(), Reputation(), Stages(), Staff(), () => System.DateTime.UtcNow, new ChaiWala.Gameplay.Tutorial.TutorialProgress());

            Assert.AreEqual(2, clock.Day);
            Assert.IsFalse(clock.IsDayActive);
            Assert.IsFalse(clock.IsPaused);
        }

        [Test]
        public void Save_WithARush_LetsTheGameSceneResumeItAgain()
        {
            var service = new ProgressService(_store, _store.Load(), new CoinWallet(0), new FakeGameClock(), Inventory(), Reputation(), Stages(), Staff(), () => System.DateTime.UtcNow, new ChaiWala.Gameplay.Tutorial.TutorialProgress());
            service.Save(new RushSnapshot { Phase = RushPhase.Open, Served = 4 });

            Assert.AreEqual(4, service.TakePendingRush().Served);
            Assert.IsNull(service.TakePendingRush());
        }

        [Test]
        public void TakePendingRush_HandsOutOnce()
        {
            var data = new ProgressData { Day = 1, Rush = new RushSnapshot { Phase = RushPhase.Closing } };
            var service = new ProgressService(_store, data, new CoinWallet(0), new FakeGameClock(), Inventory(), Reputation(), Stages(), Staff(), () => System.DateTime.UtcNow, new ChaiWala.Gameplay.Tutorial.TutorialProgress());

            Assert.IsNotNull(service.TakePendingRush());
            Assert.IsNull(service.TakePendingRush());
        }

        [Test]
        public void Load_RepairsBadValues()
        {
            _store.Write(new ProgressData { Coins = -5, Day = 2, Rush = new RushSnapshot { Phase = RushPhase.Finished } });

            var loaded = _store.Load();

            Assert.AreEqual(0, loaded.Coins);
            Assert.IsNull(loaded.Rush, "A finished rush cannot resume.");
        }

        [Test]
        public void ResolveStage_UnknownId_FallsBackToFirstStage()
        {
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("not in content"));

            Assert.AreSame(_stage1, _store.ResolveStage("removed_stage"));
        }
    }
}
