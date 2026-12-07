using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChaiWala.Gameplay.Upgrades
{
    /// <summary>
    /// Coin cost of levelling something up: reaching level L (2..MaxLevel) costs
    /// BaseCost × Growth^(L-2), rounded to whole coins. Level 1 is free.
    /// </summary>
    [Serializable]
    public struct UpgradeCurve
    {
        public const int FirstLevel = 1;

        [SerializeField, Min(0), Tooltip("Coins to go from level 1 to level 2.")] private long _baseCost;
        [SerializeField, Min(1f), Tooltip("Each further level costs this many times the previous one.")] private float _growth;
        [SerializeField, Min(FirstLevel), Tooltip("Highest level; 1 means it cannot be levelled.")] private int _maxLevel;

        public UpgradeCurve(long baseCost, float growth, int maxLevel)
        {
            _baseCost = baseCost;
            _growth = growth;
            _maxLevel = maxLevel;
        }

        public long BaseCost => _baseCost;

        public float Growth => _growth;

        public int MaxLevel => _maxLevel;

        /// <summary>Coins needed to go from level - 1 to <paramref name="level"/>. Saturates at long.MaxValue.</summary>
        public long CostToReach(int level)
        {
            if (level <= FirstLevel || level > _maxLevel)
            {
                throw new ArgumentOutOfRangeException(nameof(level), level, $"Level must be {FirstLevel + 1}-{_maxLevel}.");
            }

            var cost = Math.Round(_baseCost * Math.Pow(_growth, level - FirstLevel - 1));
            return cost >= long.MaxValue ? long.MaxValue : (long)cost;
        }

        public void CollectErrors(string label, ICollection<string> errors)
        {
            if (_maxLevel < FirstLevel)
            {
                errors.Add($"{label}: max level must be {FirstLevel} or more (is {_maxLevel}).");
            }

            if (_maxLevel > FirstLevel && _baseCost <= 0)
            {
                errors.Add($"{label}: base cost must be above 0 when levels can be bought (is {_baseCost}).");
            }

            if (!(_growth >= 1f) || float.IsInfinity(_growth))
            {
                errors.Add($"{label}: growth must be 1 or more (is {_growth}).");
            }
        }
    }
}
