using System;

namespace ChaiWala.Core.Clock
{
    /// <summary>
    /// In-game clock that advances only during active play. A day runs from the configured start hour
    /// to the end hour, then stops until <see cref="StartNextDay"/> is called.
    /// </summary>
    public interface IGameClock
    {
        /// <summary>Current day number; 0 before the first day starts.</summary>
        int Day { get; }

        /// <summary>In-game hour of the current day, e.g. 8.5 is 8:30.</summary>
        float TimeOfDayHours { get; }

        /// <summary>0 at day start, 1 at day end.</summary>
        float DayProgress { get; }

        /// <summary>A day has started and has not yet reached its end hour.</summary>
        bool IsDayActive { get; }

        bool IsPaused { get; }

        event Action<int> DayStarted;

        event Action<int> DayEnded;

        /// <exception cref="InvalidOperationException">A day is already active.</exception>
        void StartNextDay();

        /// <summary>
        /// Puts the clock back to a saved day and time without raising events. The time is clamped to
        /// the day's hours; an inactive day sits at its end, so <see cref="StartNextDay"/> starts day + 1.
        /// </summary>
        void Restore(int day, float timeOfDayHours, bool isDayActive);

        void Pause();

        void Resume();
    }
}
