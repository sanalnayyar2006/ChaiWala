using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChaiWala.Gameplay.Stats
{
    /// <summary>One effect: a stat, how it changes, and by how much (e.g. BrewSpeed × 1.2).</summary>
    [Serializable]
    public struct StatModifier
    {
        [SerializeField] private StatType _stat;
        [SerializeField] private StatOperation _operation;
        [SerializeField] private float _value;

        public StatModifier(StatType stat, StatOperation operation, float value)
        {
            _stat = stat;
            _operation = operation;
            _value = value;
        }

        public StatType Stat => _stat;

        public StatOperation Operation => _operation;

        public float Value => _value;

        public void CollectErrors(string label, ICollection<string> errors)
        {
            if (!Enum.IsDefined(typeof(StatType), _stat))
            {
                errors.Add($"{label}: unknown stat {(int)_stat}.");
            }

            if (!Enum.IsDefined(typeof(StatOperation), _operation))
            {
                errors.Add($"{label}: unknown operation {(int)_operation}.");
            }

            if (float.IsNaN(_value) || float.IsInfinity(_value))
            {
                errors.Add($"{label}: value must be a finite number.");
            }
            else if (_operation == StatOperation.Multiply && _value <= 0f)
            {
                errors.Add($"{label}: multiplier must be above 0 (is {_value}).");
            }
        }
    }
}
