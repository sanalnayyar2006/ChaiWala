using System;
using UnityEngine;

namespace ChaiWala.Gameplay.Recipes
{
    /// <summary>
    /// A drink's taste, or a customer's preferred taste, on three 0-1 axes from the GDD recipe system.
    /// </summary>
    [Serializable]
    public struct FlavourProfile
    {
        public const float Min = 0f;
        public const float Max = 1f;

        [SerializeField, Range(Min, Max)] private float _sweetness;
        [SerializeField, Range(Min, Max)] private float _spice;
        [SerializeField, Range(Min, Max)] private float _milk;

        public FlavourProfile(float sweetness, float spice, float milk)
        {
            _sweetness = sweetness;
            _spice = spice;
            _milk = milk;
        }

        public float Sweetness => _sweetness;

        public float Spice => _spice;

        /// <summary>Milk ratio: 0 = no milk, 1 = all milk.</summary>
        public float Milk => _milk;

        public bool IsInRange => InRange(_sweetness) && InRange(_spice) && InRange(_milk);

        private static bool InRange(float value) => value is >= Min and <= Max;
    }
}
