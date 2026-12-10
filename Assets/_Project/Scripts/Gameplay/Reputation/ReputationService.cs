using System;
using System.Collections.Generic;
using System.Linq;
using ChaiWala.Gameplay.Progression;

namespace ChaiWala.Gameplay.Reputation
{
    public sealed class ReputationService : IReputationService
    {
        private readonly ReputationConfig _config;
        private readonly List<float> _days = new();

        public ReputationService(ReputationConfig config)
        {
            _config = config != null ? config : throw new ArgumentNullException(nameof(config));
        }

        public float Stars => _days.Count == 0 ? _config.StartingStars : _days.Average();

        public IReadOnlyList<float> Days => _days;

        public event Action<float> Changed;

        public void RecordDay(float rating, int ratedCustomers)
        {
            if (ratedCustomers <= 0 || !IsValid(rating))
            {
                return;
            }

            _days.Add(rating);
            TrimToWindow();
            Changed?.Invoke(Stars);
        }

        /// <summary>Loads saved day ratings, oldest first. Invalid values are dropped; only the newest window is kept.</summary>
        internal void Restore(IEnumerable<float> days)
        {
            _days.Clear();
            if (days != null)
            {
                _days.AddRange(days.Where(IsValid));
            }

            TrimToWindow();
        }

        private void TrimToWindow()
        {
            var excess = _days.Count - _config.WindowDays;
            if (excess > 0)
            {
                _days.RemoveRange(0, excess);
            }
        }

        private static bool IsValid(float rating) => !float.IsNaN(rating) && ReputationScale.IsInRange(rating);
    }
}
