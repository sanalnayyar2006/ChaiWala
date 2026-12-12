using System;
using System.Collections.Generic;
using ChaiWala.Gameplay.Equipment;
using ChaiWala.Gameplay.Upgrades;

namespace ChaiWala.Gameplay.Stats
{
    /// <summary>
    /// Effects of the player's owned equipment. Each owned tier contributes its base effects once and its
    /// per-level effects once per level above 1. Adds are summed; multipliers compound
    /// (×0.75 per level at level 3 is ×0.5625).
    /// </summary>
    public sealed class EquipmentStats : IStatProvider
    {
        private readonly IEquipmentInventory _inventory;

        public EquipmentStats(IEquipmentInventory inventory)
        {
            _inventory = inventory ?? throw new ArgumentNullException(nameof(inventory));
        }

        public float Evaluate(StatType stat, float baseValue)
        {
            var add = 0f;
            var multiply = 1f;
            foreach (var line in _inventory.Lines)
            {
                if (!line.IsOwned)
                {
                    continue;
                }

                var progression = line.Tier.Progression;
                Accumulate(progression.BaseEffects, stat, 1, ref add, ref multiply);
                Accumulate(progression.PerLevelEffects, stat, line.Level - UpgradeCurve.FirstLevel, ref add, ref multiply);
            }

            return (baseValue + add) * multiply;
        }

        internal static void Accumulate(IReadOnlyList<StatModifier> modifiers, StatType stat, int times, ref float add, ref float multiply)
        {
            if (times <= 0)
            {
                return;
            }

            foreach (var modifier in modifiers)
            {
                if (modifier.Stat != stat)
                {
                    continue;
                }

                if (modifier.Operation == StatOperation.Add)
                {
                    add += modifier.Value * times;
                }
                else
                {
                    multiply *= (float)Math.Pow(modifier.Value, times);
                }
            }
        }
    }
}
