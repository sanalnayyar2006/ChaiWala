using System;

namespace ChaiWala.Gameplay.Equipment
{
    /// <summary>The player's progress on one equipment line: which tier they own and its level.</summary>
    public sealed class OwnedEquipment
    {
        public const int NotOwned = -1;

        internal OwnedEquipment(EquipmentDefinition definition, int tierIndex, int level)
        {
            Definition = definition != null ? definition : throw new ArgumentNullException(nameof(definition));
            Set(tierIndex, level);
        }

        public EquipmentDefinition Definition { get; }

        /// <summary>Index into <see cref="EquipmentDefinition.Tiers"/>, or <see cref="NotOwned"/>.</summary>
        public int TierIndex { get; private set; }

        /// <summary>1-based level within the owned tier; 0 when not owned.</summary>
        public int Level { get; private set; }

        public bool IsOwned => TierIndex != NotOwned;

        /// <summary>The owned tier, or null when not owned.</summary>
        public EquipmentTier Tier => IsOwned ? Definition.Tiers[TierIndex] : null;

        internal void Set(int tierIndex, int level)
        {
            TierIndex = tierIndex;
            Level = tierIndex == NotOwned ? 0 : level;
        }
    }
}
