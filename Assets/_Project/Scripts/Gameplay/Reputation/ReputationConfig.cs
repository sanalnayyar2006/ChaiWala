using System.Collections.Generic;
using ChaiWala.Gameplay.Progression;
using UnityEngine;

namespace ChaiWala.Gameplay.Reputation
{
    /// <summary>
    /// Tuning for reputation: stars each customer gives, and how days roll up. Reputation is the
    /// average of the last <see cref="WindowDays"/> day ratings; a day's rating is the average of its customers' stars.
    /// </summary>
    [CreateAssetMenu(fileName = "ReputationConfig", menuName = "ChaiWala/Gameplay/Reputation Config")]
    public sealed class ReputationConfig : ScriptableObject, ICustomerRating
    {
        [SerializeField, Range(ReputationScale.MinStars, ReputationScale.MaxStars), Tooltip("Reputation before the first day is rated.")]
        private float _startingStars = 3f;

        [SerializeField, Min(1), Tooltip("Days averaged into reputation.")]
        private int _windowDays = 7;

        [SerializeField, Range(0f, 1f), Tooltip("Patience left when the order was taken at or above which a serve counts as quick.")]
        private float _quickServePatience = 0.66f;

        [SerializeField, Range(0f, 1f), Tooltip("Patience left at or above which a serve counts as OK (below it: slow).")]
        private float _okServePatience = 0.33f;

        [SerializeField, Range(ReputationScale.MinStars, ReputationScale.MaxStars)] private float _quickServeStars = 5f;
        [SerializeField, Range(ReputationScale.MinStars, ReputationScale.MaxStars)] private float _okServeStars = 4f;
        [SerializeField, Range(ReputationScale.MinStars, ReputationScale.MaxStars)] private float _slowServeStars = 3f;
        [SerializeField, Range(ReputationScale.MinStars, ReputationScale.MaxStars)] private float _walkedPastStars = 2f;
        [SerializeField, Range(ReputationScale.MinStars, ReputationScale.MaxStars)] private float _leftWaitingStars = 1f;

        public float StartingStars => _startingStars;

        public int WindowDays => _windowDays;

        public float Rate(CustomerOutcome outcome, float patienceFraction)
        {
            return outcome switch
            {
                CustomerOutcome.Served when patienceFraction >= _quickServePatience => _quickServeStars,
                CustomerOutcome.Served when patienceFraction >= _okServePatience => _okServeStars,
                CustomerOutcome.Served => _slowServeStars,
                CustomerOutcome.WalkedPast => _walkedPastStars,
                _ => _leftWaitingStars,
            };
        }

        public void CollectErrors(ICollection<string> errors)
        {
            if (_windowDays < 1)
            {
                errors.Add($"window days must be 1 or more (is {_windowDays}).");
            }

            if (!(_okServePatience <= _quickServePatience))
            {
                errors.Add($"OK serve patience ({_okServePatience}) must not exceed quick serve patience ({_quickServePatience}).");
            }

            foreach (var (label, stars) in new[]
                     {
                         ("starting", _startingStars), ("quick serve", _quickServeStars), ("OK serve", _okServeStars),
                         ("slow serve", _slowServeStars), ("walked past", _walkedPastStars), ("left waiting", _leftWaitingStars),
                     })
            {
                if (!ReputationScale.IsInRange(stars))
                {
                    errors.Add($"{label} stars must be {ReputationScale.MinStars}-{ReputationScale.MaxStars} (is {stars}).");
                }
            }
        }
    }
}
