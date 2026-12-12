using System;
using ChaiWala.Gameplay.Staff;
using ChaiWala.Gameplay.Upgrades;

namespace ChaiWala.Gameplay.Stats
{
    /// <summary>Effects of hired staff, counted like equipment: base effects once, per-level effects once per level above 1.</summary>
    public sealed class StaffStats : IStatProvider
    {
        private readonly IStaffRoster _roster;

        public StaffStats(IStaffRoster roster)
        {
            _roster = roster ?? throw new ArgumentNullException(nameof(roster));
        }

        public float Evaluate(StatType stat, float baseValue)
        {
            var add = 0f;
            var multiply = 1f;
            foreach (var staff in _roster.Staff)
            {
                if (!staff.IsHired)
                {
                    continue;
                }

                var progression = staff.Definition.Progression;
                EquipmentStats.Accumulate(progression.BaseEffects, stat, 1, ref add, ref multiply);
                EquipmentStats.Accumulate(progression.PerLevelEffects, stat, staff.Level - UpgradeCurve.FirstLevel, ref add, ref multiply);
            }

            return (baseValue + add) * multiply;
        }
    }
}
