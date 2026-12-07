using UnityEngine;

namespace ChaiWala.Core.Clock
{
    /// <summary>Shape of one in-game day: the hours it covers and how long it lasts in real active play.</summary>
    [CreateAssetMenu(fileName = "TimeConfig", menuName = "ChaiWala/Core/Time Config")]
    public sealed class TimeConfig : ScriptableObject
    {
        private const float HoursPerDay = 24f;

        [SerializeField, Range(0f, HoursPerDay)] private float _dayStartHour = 8f;
        [SerializeField, Range(0f, HoursPerDay)] private float _dayEndHour = 19f;
        [SerializeField, Min(1f)] private float _activeSecondsPerDay = 480f;

        public float DayStartHour => _dayStartHour;

        public float DayEndHour => _dayEndHour;

        /// <summary>Real seconds of active play from day start to day end.</summary>
        public float ActiveSecondsPerDay => _activeSecondsPerDay;

        public bool IsValid(out string error)
        {
            if (_dayEndHour <= _dayStartHour)
            {
                error = $"Day end hour ({_dayEndHour}) must be after start hour ({_dayStartHour}).";
                return false;
            }

            if (_activeSecondsPerDay <= 0f)
            {
                error = "Active seconds per day must be positive.";
                return false;
            }

            error = null;
            return true;
        }

        private void OnValidate()
        {
            if (!IsValid(out var error))
            {
                Debug.LogWarning($"{name}: {error}", this);
            }
        }
    }
}
