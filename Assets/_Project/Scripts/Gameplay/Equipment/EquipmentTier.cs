using System;
using System.Collections.Generic;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Stats;
using ChaiWala.Gameplay.Upgrades;
using UnityEngine;

namespace ChaiWala.Gameplay.Equipment
{
    /// <summary>
    /// One tier of an equipment line (e.g. Gas stove). A new tier starts again at level 1.
    /// Effects at level L = <see cref="BaseEffects"/> plus <see cref="PerLevelEffects"/> applied (L - 1) times.
    /// </summary>
    [Serializable]
    public sealed class EquipmentTier
    {
        [SerializeField] private string _displayName;
        [SerializeField, Tooltip("Stage needed to buy this tier.")] private StageDefinition _requiredStage;
        [SerializeField, Min(0), Tooltip("Coins to buy this tier; 0 for a line's starting tier.")] private long _unlockCost;
        [SerializeField] private UpgradeCurve _levels = new(1, 1f, 1);
        [SerializeField, Tooltip("Stage needed for higher levels, in ascending level order.")]
        private List<LevelGate> _levelGates = new();
        [SerializeField, Tooltip("Effects at level 1.")] private List<StatModifier> _baseEffects = new();
        [SerializeField, Tooltip("Effects added for each level above 1.")] private List<StatModifier> _perLevelEffects = new();

        public string DisplayName => _displayName;

        public StageDefinition RequiredStage => _requiredStage;

        public long UnlockCost => _unlockCost;

        public UpgradeCurve Levels => _levels;

        public IReadOnlyList<LevelGate> LevelGates => _levelGates;

        public IReadOnlyList<StatModifier> BaseEffects => _baseEffects;

        public IReadOnlyList<StatModifier> PerLevelEffects => _perLevelEffects;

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

            _levels.CollectErrors($"{label} levels", errors);
            CollectGateErrors(label, errors);

            for (var index = 0; index < _baseEffects.Count; index++)
            {
                _baseEffects[index].CollectErrors($"{label} base effect {index}", errors);
            }

            for (var index = 0; index < _perLevelEffects.Count; index++)
            {
                _perLevelEffects[index].CollectErrors($"{label} per-level effect {index}", errors);
            }
        }

        private void CollectGateErrors(string label, ICollection<string> errors)
        {
            var previousLevel = UpgradeCurve.FirstLevel;
            var previousStage = _requiredStage != null ? _requiredStage.Number : 0;
            for (var index = 0; index < _levelGates.Count; index++)
            {
                var gate = _levelGates[index];
                var gateLabel = $"{label} level gate {index}";
                if (gate.Level <= previousLevel || gate.Level > _levels.MaxLevel)
                {
                    errors.Add($"{gateLabel}: level must be above {previousLevel} and at most {_levels.MaxLevel} (is {gate.Level}).");
                }

                if (gate.RequiredStage == null)
                {
                    errors.Add($"{gateLabel}: required stage is not set.");
                    continue;
                }

                if (gate.RequiredStage.Number <= previousStage)
                {
                    errors.Add($"{gateLabel}: stage must be later than the previous requirement.");
                }

                previousLevel = gate.Level;
                previousStage = gate.RequiredStage.Number;
            }
        }
    }
}
