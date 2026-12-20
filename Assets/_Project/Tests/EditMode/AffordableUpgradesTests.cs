using System;
using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Equipment;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Upgrades;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    /// <summary>Stove: Gas Stove (free, level-up 50); Tandoor: unowned, unlock 120.</summary>
    public sealed class AffordableUpgradesTests
    {
        private RushTestContent _content;
        private EquipmentInventory _inventory;
        private CoinWallet _wallet;
        private UpgradeService _service;
        private AffordableUpgrades _affordable;

        [SetUp]
        public void SetUp()
        {
            _content = new RushTestContent();
            var stage = _content.Stage(1);
            var stove = _content.Equipment("stove").Tier("Gas Stove", stage, 0, 50, 2f, 3).Build();
            var tandoor = _content.Equipment("tandoor").Tier("Tandoor", stage, 120, 10, 1f, 2).Build();
            _inventory = new EquipmentInventory(new FakeContentDatabase(stove, tandoor));
            _wallet = new CoinWallet(60);
            _service = new UpgradeService(_inventory, _wallet, () => stage);
            _affordable = new AffordableUpgrades(_inventory, _service, new FakeStaffRoster(new ContentTestUtility(), 0), _wallet, new StubStages());
        }

        [TearDown]
        public void TearDown() => _content.DestroyAll();

        [Test]
        public void Count_IncludesOnlyOffersThePlayerCanAfford()
        {
            Assert.AreEqual(1, _affordable.Count, "60 coins buys the stove level (50), not the tandoor (120).");
        }

        [Test]
        public void CoinsChange_RecountsAndRaisesChanged()
        {
            var raised = -1;
            _affordable.Changed += count => raised = count;

            _wallet.Add(60);

            Assert.AreEqual(2, _affordable.Count);
            Assert.AreEqual(2, raised);
        }

        [Test]
        public void SameCount_DoesNotRaiseChanged()
        {
            var raised = false;
            _affordable.Changed += _ => raised = true;

            _wallet.Add(1);

            Assert.IsFalse(raised);
        }

        private sealed class StubStages : IStageProgression
        {
            public StageDefinition Current => null;

            public event Action<StageDefinition> Advanced
            {
                add { }
                remove { }
            }

            public StageAdvanceCheck Check() => throw new NotSupportedException();

            public bool TryAdvance() => throw new NotSupportedException();
        }
    }
}
