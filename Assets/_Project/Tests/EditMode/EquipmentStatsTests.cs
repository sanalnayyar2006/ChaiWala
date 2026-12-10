using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Equipment;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Rush;
using ChaiWala.Gameplay.Stats;
using ChaiWala.Gameplay.Upgrades;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    public sealed class EquipmentStatsTests
    {
        private const float Tolerance = 1e-4f;

        private RushTestContent _content;
        private StageDefinition _stage;
        private EquipmentInventory _inventory;
        private UpgradeService _upgrades;
        private EquipmentStats _stats;

        [SetUp]
        public void SetUp()
        {
            _content = new RushTestContent();
            _stage = _content.Stage(1);
            var stove = _content.Equipment("stove")
                .Tier("Gas Stove", _stage, 0, 1, 1f, 6)
                .PerLevel(StatType.BrewTime, StatOperation.Multiply, 0.75f)
                .Build();
            var kettle = _content.Equipment("kettle")
                .Tier("Kettle", _stage, 0, 1, 1f, 10)
                .PerLevel(StatType.KettleCapacity, StatOperation.Add, 1f)
                .Build();
            var tandoor = _content.Equipment("tandoor")
                .Tier("Tandoor", _stage, 50, 1, 1f, 2)
                .BaseEffect(StatType.BrewTime, StatOperation.Multiply, 0.5f)
                .Build();
            _inventory = new EquipmentInventory(new FakeContentDatabase(stove, kettle, tandoor));
            _upgrades = new UpgradeService(_inventory, new CoinWallet(1000), () => _stage);
            _stats = new EquipmentStats(_inventory);
        }

        [TearDown]
        public void TearDown() => _content.DestroyAll();

        [Test]
        public void LevelOne_HasNoPerLevelEffect()
        {
            Assert.AreEqual(3f, _stats.Evaluate(StatType.BrewTime, 3f), Tolerance);
            Assert.AreEqual(1f, _stats.Evaluate(StatType.KettleCapacity, 1f), Tolerance);
        }

        [Test]
        public void Multipliers_CompoundPerLevel()
        {
            _upgrades.TryBuy(_inventory.Lines[0]);
            _upgrades.TryBuy(_inventory.Lines[0]);

            Assert.AreEqual(3f * 0.5625f, _stats.Evaluate(StatType.BrewTime, 3f), Tolerance);
        }

        [Test]
        public void Adds_SumPerLevel()
        {
            _upgrades.TryBuy(_inventory.Lines[1]);
            _upgrades.TryBuy(_inventory.Lines[1]);

            Assert.AreEqual(3f, _stats.Evaluate(StatType.KettleCapacity, 1f), Tolerance);
        }

        [Test]
        public void BaseEffects_ApplyOnlyWhenOwned()
        {
            Assert.AreEqual(4f, _stats.Evaluate(StatType.BrewTime, 4f), Tolerance);

            _upgrades.TryBuy(_inventory.Lines[2]);

            Assert.AreEqual(2f, _stats.Evaluate(StatType.BrewTime, 4f), Tolerance);
        }

        [Test]
        public void BrewRules_UseStatsAndConfig()
        {
            var recipe = _content.Recipe("chai", _stage, 10, 4f);
            var rules = new BrewRules(_stats, _content.Config());
            _upgrades.TryBuy(_inventory.Lines[0]);
            _upgrades.TryBuy(_inventory.Lines[1]);

            Assert.AreEqual(3f, rules.BrewSeconds(recipe), Tolerance);
            Assert.AreEqual(2, rules.KettleCapacity);
        }
    }
}
