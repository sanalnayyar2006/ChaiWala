using UnityEngine;

namespace ChaiWala.UI.Hud
{
    /// <summary>Converts the clock's fractional hours (8.5 = 8:30) into whole hours and minutes.</summary>
    public static class ClockTime
    {
        private const int MinutesPerHour = 60;

        public static int ToTotalMinutes(float hours) => Mathf.FloorToInt(hours * MinutesPerHour);

        public static void Split(int totalMinutes, out int hours, out int minutes)
        {
            hours = totalMinutes / MinutesPerHour;
            minutes = totalMinutes % MinutesPerHour;
        }
    }
}
