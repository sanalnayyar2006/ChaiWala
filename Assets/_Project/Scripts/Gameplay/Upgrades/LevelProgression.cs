using System;
using System.Collections.Generic;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Stats;
using UnityEngine;

namespace ChaiWala.Gameplay.Upgrades
{
    /// <summary>
    /// How something levels up with coins (equipment tiers, staff): the cost curve, stage gates
    /// on higher levels, and effects. Effects at level L = <see cref="BaseEffects"/> plus
    /// <see cref="PerLevelEffects"/> applied (L - 1) times.
    /// </summary>
    [Serializable]
    public sealed class LevelProgression
    {
        [SerializeField] private UpgradeCurve _levels = new(1, 1f, 1);
        [SerializeField, Tooltip("Stage needed for higher levels, in ascending level order.")]
        private List<LevelGate> _levelGates = new();
        [SerializeField, Tooltip("Effects at level 1.")] private List<StatModifier> _baseEffects = new();
        [SerializeField, Tooltip("Effects added for each level above 1.")] private List<StatModifier> _perLevelEffects = new();

        public UpgradeCurve Levels => _levels;

        public IReadOnlyList<LevelGate> LevelGates => _levelGates;

        public IReadOnlyList<StatModifier> BaseEffects => _baseEffects;

        public IReadOnlyList<StatModifier> PerLevelEffects => _perLevelEffects;

        /// <summary>The stage of the last gate at or below <paramref name="level"/>, or null if none applies.</summary>
        public StageDefinition RequiredStageForLevel(int level)
        {
            StageDefinition required = null;
            foreach (var gate in _levelGates)
            {
                if (gate.Level <= level)
                {
                    required = gate.RequiredStage;
                }
            }

            return required;
        }

        /// <param name="unlockStageNumber">Stage number of the owner's own requirement; gates must be later. 0 if unknown.</param>
        public void CollectErrors(string label, int unlockStageNumber, ICollection<string> errors)
        {
            _levels.CollectErrors($"{label} levels", errors);
            CollectGateErrors(label, unlockStageNumber, errors);

            for (var index = 0; index < _baseEffects.Count; index++)
            {
                _baseEffects[index].CollectErrors($"{label} base effect {index}", errors);
            }

            for (var index = 0; index < _perLevelEffects.Count; index++)
            {
                _perLevelEffects[index].CollectErrors($"{label} per-level effect {index}", errors);
            }
        }

        private void CollectGateErrors(string label, int unlockStageNumber, ICollection<string> errors)
        {
            var previousLevel = UpgradeCurve.FirstLevel;
            var previousStage = unlockStageNumber;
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
