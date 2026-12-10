using ChaiWala.Gameplay.Progression;

namespace ChaiWala.Gameplay.Upgrades
{
    public enum UpgradeOfferKind
    {
        /// <summary>Buy the next level of the owned tier.</summary>
        LevelUp,

        /// <summary>Buy the next tier (or the first, if the line is not owned); it starts at level 1.</summary>
        UnlockTier,

        /// <summary>Last tier at its max level: nothing left to buy.</summary>
        Maxed,

        /// <summary>The next purchase needs a later stage.</summary>
        NeedsStage,
    }

    /// <summary>What the next purchase on an equipment line would be.</summary>
    public readonly struct UpgradeOffer
    {
        public UpgradeOffer(UpgradeOfferKind kind, long cost, int tierIndex, int level, StageDefinition requiredStage)
        {
            Kind = kind;
            Cost = cost;
            TierIndex = tierIndex;
            Level = level;
            RequiredStage = requiredStage;
        }

        public UpgradeOfferKind Kind { get; }

        public long Cost { get; }

        /// <summary>Tier owned after buying.</summary>
        public int TierIndex { get; }

        /// <summary>Level after buying.</summary>
        public int Level { get; }

        /// <summary>The stage needed, when <see cref="Kind"/> is <see cref="UpgradeOfferKind.NeedsStage"/>.</summary>
        public StageDefinition RequiredStage { get; }

        public bool CanBuy => Kind is UpgradeOfferKind.LevelUp or UpgradeOfferKind.UnlockTier;
    }
}
