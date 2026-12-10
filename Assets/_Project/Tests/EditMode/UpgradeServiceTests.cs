using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Equipment;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Upgrades;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    /// <summary>Stove: Gas Stove (free, 3 levels, cost 50 ×2, level 3 needs stage 2), then Clay Stove (300, stage 2).</summary>
    public sealed class UpgradeServiceTests
    {
        private RushTestContent _content;
        private StageDefinition _stage1;
        private StageDefinition _stage2;
        private StageDefinition _currentStage;
        private EquipmentInventory _inventory;
        private CoinWallet _wallet;
        private UpgradeService _service;
        private OwnedEquipment _stove;
        private OwnedEquipment _tandoor;

        [SetUp]
        public void SetUp()
        {
            _content = new RushTestContent();
            _stage1 = _content.Stage(1);
            _stage2 = _content.Stage(2);
            var stove = _content.Equipment("stove")
                .Tier("Gas Stove", _stage1, 0, 50, 2f, 3).Gate(3, _stage2)
                .Tier("Clay Stove", _stage2, 300, 100, 2f, 2)
                .Build();
            var tandoor = _content.Equipment("tandoor").Tier("Tandoor", _stage1, 120, 10, 1f, 2).Build();
            _inventory = new EquipmentInventory(new FakeContentDatabase(stove, tandoor));
            _wallet = new CoinWallet(1000);
            _currentStage = _stage1;
            _service = new UpgradeService(_inventory, _wallet, () => _currentStage);
            _stove = _inventory.Lines[0];
            _tandoor = _inventory.Lines[1];
        }

        [TearDown]
        public void TearDown() => _content.DestroyAll();

        [Test]
        public void NewGame_OwnsFreeFirstTiersOnly()
        {
            Assert.IsTrue(_stove.IsOwned);
            Assert.AreEqual(1, _stove.Level);
            Assert.IsFalse(_tandoor.IsOwned);
        }

        [Test]
        public void LevelUp_SpendsCostAndRaisesLevel()
        {
            var purchased = 0;
            _service.Purchased += _ => purchased++;

            var offer = _service.GetOffer(_stove);
            Assert.AreEqual(UpgradeOfferKind.LevelUp, offer.Kind);
            Assert.AreEqual(50, offer.Cost);

            Assert.IsTrue(_service.TryBuy(_stove));
            Assert.AreEqual(2, _stove.Level);
            Assert.AreEqual(950, _wallet.Balance);
            Assert.AreEqual(1, purchased);
        }

        [Test]
        public void CannotAfford_BuysNothing()
        {
            _wallet.TrySpend(990);

            Assert.IsFalse(_service.TryBuy(_stove));
            Assert.AreEqual(1, _stove.Level);
            Assert.AreEqual(10, _wallet.Balance);
        }

        [Test]
        public void LevelGate_NeedsLaterStage()
        {
            _service.TryBuy(_stove);

            var offer = _service.GetOffer(_stove);

            Assert.AreEqual(UpgradeOfferKind.NeedsStage, offer.Kind);
            Assert.AreSame(_stage2, offer.RequiredStage);
            Assert.IsFalse(_service.TryBuy(_stove));
        }

        [Test]
        public void NextTier_OnlyAtMaxLevel_AndResetsToLevelOne()
        {
            _currentStage = _stage2;
            Assert.AreEqual(UpgradeOfferKind.LevelUp, _service.GetOffer(_stove).Kind);
            _service.TryBuy(_stove);
            _service.TryBuy(_stove);

            var offer = _service.GetOffer(_stove);
            Assert.AreEqual(UpgradeOfferKind.UnlockTier, offer.Kind);
            Assert.AreEqual(300, offer.Cost);

            Assert.IsTrue(_service.TryBuy(_stove));
            Assert.AreEqual(1, _stove.TierIndex);
            Assert.AreEqual(1, _stove.Level);
            Assert.AreEqual(1000 - 50 - 100 - 300, _wallet.Balance);
        }

        [Test]
        public void LastTierAtMax_IsMaxed()
        {
            _currentStage = _stage2;
            for (var i = 0; i < 4; i++)
            {
                _service.TryBuy(_stove);
            }

            Assert.AreEqual(UpgradeOfferKind.Maxed, _service.GetOffer(_stove).Kind);
            Assert.IsFalse(_service.TryBuy(_stove));
        }

        [Test]
        public void UnownedLine_BuysFirstTier()
        {
            Assert.AreEqual(UpgradeOfferKind.UnlockTier, _service.GetOffer(_tandoor).Kind);

            Assert.IsTrue(_service.TryBuy(_tandoor));

            Assert.IsTrue(_tandoor.IsOwned);
            Assert.AreEqual(1, _tandoor.Level);
            Assert.AreEqual(880, _wallet.Balance);
        }

        [Test]
        public void Inventory_CaptureAndRestore_RoundTripsAndClamps()
        {
            _service.TryBuy(_stove);
            var saved = _inventory.Capture();
            var restored = new EquipmentInventory(new FakeContentDatabase(_stove.Definition, _tandoor.Definition));

            restored.Restore(saved);
            Assert.AreEqual(2, restored.Lines[0].Level);

            restored.Restore(new[]
            {
                new EquipmentSaveEntry { EquipmentId = "stove", TierIndex = 9, Level = 99 },
                new EquipmentSaveEntry { EquipmentId = "removed", TierIndex = 0, Level = 2 },
            });
            Assert.AreEqual(1, restored.Lines[0].TierIndex);
            Assert.AreEqual(2, restored.Lines[0].Level);
        }
    }
}
