using System.Collections.Generic;
using ChaiWala.Gameplay.Content;
using UnityEngine;

namespace ChaiWala.Gameplay.Progression
{
    /// <summary>
    /// One step of the cart-to-empire progression. Content declares the stage that unlocks it,
    /// so stages hold only their own entry requirements.
    /// </summary>
    [CreateAssetMenu(fileName = "Stage", menuName = "ChaiWala/Content/Stage")]
    public sealed class StageDefinition : ContentDefinition
    {
        [SerializeField] private string _displayName;
        [SerializeField, Min(1), Tooltip("Position in the progression: 1 = first stage. Numbers must run 1, 2, 3... with no gaps.")]
        private int _number = 1;
        [SerializeField, Range(ReputationScale.MinStars, ReputationScale.MaxStars), Tooltip("Minimum star reputation to enter.")]
        private float _requiredReputation;
        [SerializeField, Min(0), Tooltip("Coin reserve needed to enter.")]
        private long _requiredCoins;

        public string DisplayName => _displayName;

        public int Number => _number;

        public float RequiredReputation => _requiredReputation;

        public long RequiredCoins => _requiredCoins;

        public override void CollectErrors(ICollection<string> errors)
        {
            if (string.IsNullOrWhiteSpace(_displayName))
            {
                errors.Add("display name is empty.");
            }

            if (_number < 1)
            {
                errors.Add($"stage number must be 1 or more (is {_number}).");
            }

            if (!ReputationScale.IsInRange(_requiredReputation))
            {
                errors.Add($"required reputation must be {ReputationScale.MinStars}-{ReputationScale.MaxStars} (is {_requiredReputation}).");
            }

            if (_requiredCoins < 0)
            {
                errors.Add($"required coins cannot be negative (is {_requiredCoins}).");
            }
        }
    }
}
