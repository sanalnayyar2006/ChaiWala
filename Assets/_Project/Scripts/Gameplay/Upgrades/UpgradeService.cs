using System;
using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Equipment;
using ChaiWala.Gameplay.Progression;

namespace ChaiWala.Gameplay.Upgrades
{
    /// <summary>
    /// Upgrade rules: levels go up one at a time within a tier, gated by stage; the next tier needs the
    /// current tier at its max level and the tier's stage, and starts again at level 1.
    /// </summary>
    public sealed class UpgradeService : IUpgradeService
    {
        private readonly EquipmentInventory _inventory;
        private readonly ICoinWallet _wallet;
        private readonly Func<StageDefinition> _currentStage;

        /// <param name="currentStage">The player's stage at the time of asking.</param>
        public UpgradeService(EquipmentInventory inventory, ICoinWallet wallet, Func<StageDefinition> currentStage)
        {
            _inventory = inventory ?? throw new ArgumentNullException(nameof(inventory));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _currentStage = currentStage ?? throw new ArgumentNullException(nameof(currentStage));
        }

        public event Action<OwnedEquipment> Purchased;

        public UpgradeOffer GetOffer(OwnedEquipment line)
        {
            if (line == null)
            {
                throw new ArgumentNullException(nameof(line));
            }

            var tiers = line.Definition.Tiers;
            if (line.IsOwned)
            {
                var levels = line.Tier.Progression.Levels;
                if (line.Level < levels.MaxLevel)
                {
                    var nextLevel = line.Level + 1;
                    return Gate(
                        RequiredStageForLevel(line.Tier, nextLevel),
                        new UpgradeOffer(UpgradeOfferKind.LevelUp, levels.CostToReach(nextLevel), line.TierIndex, nextLevel, null));
                }
            }

            var nextTier = line.TierIndex + 1;
            if (nextTier >= tiers.Count)
            {
                return new UpgradeOffer(UpgradeOfferKind.Maxed, 0, line.TierIndex, line.Level, null);
            }

            var tier = tiers[nextTier];
            return Gate(
                tier.RequiredStage,
                new UpgradeOffer(UpgradeOfferKind.UnlockTier, tier.UnlockCost, nextTier, UpgradeCurve.FirstLevel, null));
        }

        public bool TryBuy(OwnedEquipment line)
        {
            var offer = GetOffer(line);
            if (!offer.CanBuy || !_wallet.TrySpend(offer.Cost))
            {
                return false;
            }

            _inventory.Set(line, offer.TierIndex, offer.Level);
            Purchased?.Invoke(line);
            return true;
        }

        private UpgradeOffer Gate(StageDefinition required, UpgradeOffer offer)
        {
            var current = _currentStage();
            if (required != null && (current == null || current.Number < required.Number))
            {
                return new UpgradeOffer(UpgradeOfferKind.NeedsStage, offer.Cost, offer.TierIndex, offer.Level, required);
            }

            return offer;
        }

        /// <summary>The stage of the last gate at or below <paramref name="level"/>, or null if none applies.</summary>
        private static StageDefinition RequiredStageForLevel(EquipmentTier tier, int level)
        {
            StageDefinition required = null;
            foreach (var gate in tier.Progression.LevelGates)
            {
                if (gate.Level <= level)
                {
                    required = gate.RequiredStage;
                }
            }

            return required;
        }
    }
}
