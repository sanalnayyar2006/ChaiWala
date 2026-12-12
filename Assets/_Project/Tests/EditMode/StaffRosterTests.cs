using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Staff;
using ChaiWala.Gameplay.Stats;
using ChaiWala.Gameplay.Upgrades;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    public sealed class StaffRosterTests
    {
        private const string Progression = "_progression.";
        private const long HireCost = 500;

        private ContentTestUtility _content;
        private StageDefinition _stage1;
        private StageDefinition _stage2;
        private StageDefinition _current;
        private EmployeeDefinition _chotu;
        private CoinWallet _wallet;
        private StaffRoster _roster;

        [SetUp]
        public void SetUp()
        {
            _content = new ContentTestUtility();
            _stage1 = CreateStage("stage_1", 1);
            _stage2 = CreateStage("stage_2", 2);
            _current = _stage2;
            _chotu = _content.Create<EmployeeDefinition>("chotu");
            SerializedTestUtility.Set(_chotu, "_displayName", p => p.stringValue = "Chotu");
            SerializedTestUtility.Set(_chotu, "_requiredStage", p => p.objectReferenceValue = _stage2);
            SerializedTestUtility.Set(_chotu, "_hireCost", p => p.longValue = HireCost);
            SerializedTestUtility.Set(_chotu, Progression + "_levels._baseCost", p => p.longValue = 100);
            SerializedTestUtility.Set(_chotu, Progression + "_levels._growth", p => p.floatValue = 1f);
            SerializedTestUtility.Set(_chotu, Progression + "_levels._maxLevel", p => p.intValue = 3);
            SerializedTestUtility.Set(_chotu, Progression + "_baseEffects", p => p.arraySize = 1);
            SerializedTestUtility.Set(_chotu, Progression + "_baseEffects.Array.data[0]._stat", p => p.enumValueIndex = (int)StatType.OrderSpeed);
            SerializedTestUtility.Set(_chotu, Progression + "_baseEffects.Array.data[0]._operation", p => p.enumValueIndex = (int)StatOperation.Add);
            SerializedTestUtility.Set(_chotu, Progression + "_baseEffects.Array.data[0]._value", p => p.floatValue = 1f);
            SerializedTestUtility.Set(_chotu, Progression + "_perLevelEffects", p => p.arraySize = 1);
            SerializedTestUtility.Set(_chotu, Progression + "_perLevelEffects.Array.data[0]._stat", p => p.enumValueIndex = (int)StatType.OrderSpeed);
            SerializedTestUtility.Set(_chotu, Progression + "_perLevelEffects.Array.data[0]._operation", p => p.enumValueIndex = (int)StatOperation.Multiply);
            SerializedTestUtility.Set(_chotu, Progression + "_perLevelEffects.Array.data[0]._value", p => p.floatValue = 2f);
            _wallet = new CoinWallet(1000);
            _roster = new StaffRoster(new FakeContentDatabase(_chotu), _wallet, () => _current);
        }

        [TearDown]
        public void TearDown() => _content.DestroyAll();

        private StageDefinition CreateStage(string id, int number)
        {
            var stage = _content.Create<StageDefinition>(id);
            SerializedTestUtility.Set(stage, "_number", p => p.intValue = number);
            return stage;
        }

        private OwnedStaff Chotu => _roster.Staff[0];

        [Test]
        public void Hire_SpendsCoins_AndStartsAtLevelOne()
        {
            Assert.IsTrue(_roster.TryBuy(Chotu));

            Assert.IsTrue(Chotu.IsHired);
            Assert.AreEqual(1, Chotu.Level);
            Assert.AreEqual(1000 - HireCost, _wallet.Balance);
        }

        [Test]
        public void Hire_BeforeHisStage_NeedsStage_AndSpendsNothing()
        {
            _current = _stage1;

            Assert.AreEqual(UpgradeOfferKind.NeedsStage, _roster.GetOffer(Chotu).Kind);
            Assert.IsFalse(_roster.TryBuy(Chotu));
            Assert.AreEqual(1000, _wallet.Balance);
        }

        [Test]
        public void Hire_WithoutEnoughCoins_ChangesNothing()
        {
            _wallet.TrySpend(600);

            Assert.IsFalse(_roster.TryBuy(Chotu));
            Assert.IsFalse(Chotu.IsHired);
        }

        [Test]
        public void Train_CostsPerLevel_UntilMax()
        {
            _roster.TryBuy(Chotu);

            Assert.AreEqual(UpgradeOfferKind.LevelUp, _roster.GetOffer(Chotu).Kind);
            Assert.IsTrue(_roster.TryBuy(Chotu));
            Assert.IsTrue(_roster.TryBuy(Chotu));
            Assert.AreEqual(3, Chotu.Level);
            Assert.AreEqual(UpgradeOfferKind.Maxed, _roster.GetOffer(Chotu).Kind);
            Assert.IsFalse(_roster.TryBuy(Chotu));
            Assert.AreEqual(1000 - HireCost - 200, _wallet.Balance);
        }

        [Test]
        public void Stats_NoOrderSpeedUntilHired_ThenGrowWithLevel()
        {
            var stats = new StaffStats(_roster);
            Assert.AreEqual(0f, stats.Evaluate(StatType.OrderSpeed, 0f), 1e-4f);

            _roster.TryBuy(Chotu);
            Assert.AreEqual(1f, stats.Evaluate(StatType.OrderSpeed, 0f), 1e-4f);

            _roster.TryBuy(Chotu);
            Assert.AreEqual(2f, stats.Evaluate(StatType.OrderSpeed, 0f), 1e-4f);
        }

        [Test]
        public void CaptureThenRestore_KeepsLevel_AndClampsToContent()
        {
            _roster.TryBuy(Chotu);
            _roster.TryBuy(Chotu);
            var saved = _roster.Capture();

            var other = new StaffRoster(new FakeContentDatabase(_chotu), new CoinWallet(0), () => _current);
            other.Restore(saved);
            Assert.AreEqual(2, other.Staff[0].Level);

            other.Restore(new[] { new StaffSaveEntry { StaffId = "chotu", Level = 99 }, new StaffSaveEntry { StaffId = "gone", Level = 1 } });
            Assert.AreEqual(3, other.Staff[0].Level);
        }
    }
}
