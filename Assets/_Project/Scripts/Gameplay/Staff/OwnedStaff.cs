using System;
using ChaiWala.Gameplay.Upgrades;

namespace ChaiWala.Gameplay.Staff
{
    /// <summary>The player's progress on one employee: not hired, or hired at a level.</summary>
    public sealed class OwnedStaff
    {
        public const int NotHired = 0;

        internal OwnedStaff(EmployeeDefinition definition)
        {
            Definition = definition != null ? definition : throw new ArgumentNullException(nameof(definition));
        }

        public EmployeeDefinition Definition { get; }

        /// <summary>1-based level once hired; <see cref="NotHired"/> before that.</summary>
        public int Level { get; private set; }

        public bool IsHired => Level >= UpgradeCurve.FirstLevel;

        internal void Set(int level) => Level = level;
    }
}
