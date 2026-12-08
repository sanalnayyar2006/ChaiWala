using System;

namespace ChaiWala.Core.Clock
{
    public sealed class GameClock : IGameClock
    {
        private readonly float _startHour;
        private readonly float _endHour;
        private readonly float _hoursPerSecond;

        public GameClock(TimeConfig config)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            if (!config.IsValid(out var error))
            {
                throw new ArgumentException(error, nameof(config));
            }

            _startHour = config.DayStartHour;
            _endHour = config.DayEndHour;
            _hoursPerSecond = (_endHour - _startHour) / config.ActiveSecondsPerDay;
            TimeOfDayHours = _startHour;
        }

        public event Action<int> DayStarted;

        public event Action<int> DayEnded;

        public int Day { get; private set; }

        public float TimeOfDayHours { get; private set; }

        public float DayProgress => (TimeOfDayHours - _startHour) / (_endHour - _startHour);

        public bool IsDayActive { get; private set; }

        public bool IsPaused { get; private set; }

        public void StartNextDay()
        {
            if (IsDayActive)
            {
                throw new InvalidOperationException($"Day {Day} is still active.");
            }

            Day++;
            TimeOfDayHours = _startHour;
            IsDayActive = true;
            DayStarted?.Invoke(Day);
        }

        public void Restore(int day, float timeOfDayHours, bool isDayActive)
        {
            if (day < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(day), day, "Day cannot be negative.");
            }

            var active = isDayActive && day > 0;
            Day = day;
            IsDayActive = active;
            TimeOfDayHours = !active
                ? (day == 0 ? _startHour : _endHour)
                : float.IsNaN(timeOfDayHours) ? _startHour : Math.Clamp(timeOfDayHours, _startHour, _endHour);
        }

        public void Pause()
        {
            IsPaused = true;
        }

        public void Resume()
        {
            IsPaused = false;
        }

        /// <summary>Advances the clock by real elapsed seconds. Driven by the app layer once per frame.</summary>
        public void Tick(float deltaSeconds)
        {
            if (!IsDayActive || IsPaused || deltaSeconds <= 0f)
            {
                return;
            }

            TimeOfDayHours = Math.Min(TimeOfDayHours + deltaSeconds * _hoursPerSecond, _endHour);
            if (TimeOfDayHours < _endHour)
            {
                return;
            }

            IsDayActive = false;
            DayEnded?.Invoke(Day);
        }
    }
}
