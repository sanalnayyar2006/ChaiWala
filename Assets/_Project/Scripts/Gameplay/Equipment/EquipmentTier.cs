using System;
using System.Collections.Generic;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Upgrades;
using UnityEngine;

namespace ChaiWala.Gameplay.Equipment
{
    /// <summary>One tier of an equipment line (e.g. Gas stove). A new tier starts again at level 1.</summary>
    [Serializable]
    public sealed class EquipmentTier
    {
        [SerializeField] private string _displayName;
        [SerializeField, Tooltip("Stage needed to buy this tier.")] private StageDefinition _requiredStage;
        [SerializeField, Min(0), Tooltip("Coins to buy this tier; 0 for a line's starting tier.")] private long _unlockCost;
        [SerializeField] private LevelProgression _progression = new();

        public string DisplayName => _displayName;

        public StageDefinition RequiredStage => _requiredStage;

        public long UnlockCost => _unlockCost;

        public LevelProgression Progression => _progression;

        public void CollectErrors(string label, ICollection<string> errors)
        {
            if (string.IsNullOrWhiteSpace(_displayName))
            {
                errors.Add($"{label}: display name is empty.");
            }

            if (_requiredStage == null)
            {
                errors.Add($"{label}: required stage is not set.");
            }

            if (_unlockCost < 0)
            {
                errors.Add($"{label}: unlock cost cannot be negative (is {_unlockCost}).");
            }

            if (_progression == null)
            {
                errors.Add($"{label}: level progression is missing.");
                return;
            }

            _progression.CollectErrors(label, _requiredStage != null ? _requiredStage.Number : 0, errors);
        }
    }
}
