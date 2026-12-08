using System;
using ChaiWala.Core.Clock;

namespace ChaiWala.Tests.EditMode
{
    public sealed class FakeGameClock : IGameClock
    {
        public int Day { get; private set; }

        public float TimeOfDayHours { get; set; }

        public float DayProgress { get; set; }

        public bool IsDayActive { get; private set; }

        public bool IsPaused { get; private set; }

        public event Action<int> DayStarted;

        public event Action<int> DayEnded;

        public void StartNextDay()
        {
            Day++;
            IsDayActive = true;
            DayStarted?.Invoke(Day);
        }

        public void EndDay()
        {
            IsDayActive = false;
            DayEnded?.Invoke(Day);
        }

        public void Restore(int day, float timeOfDayHours, bool isDayActive)
        {
            Day = day;
            TimeOfDayHours = timeOfDayHours;
            IsDayActive = isDayActive;
        }

        public void Pause() => IsPaused = true;

        public void Resume() => IsPaused = false;
    }
}
