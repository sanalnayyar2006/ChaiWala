using UnityEngine;

namespace ChaiWala.UI.Hud
{
    /// <summary>Converts the clock's fractional hours (8.5 = 8:30) into whole hours and minutes.</summary>
    public static class ClockTime
    {
        private const int MinutesPerHour = 60;

        public static int ToTotalMinutes(float hours) => Mathf.FloorToInt(hours * MinutesPerHour);

        /// <summary>Turns a 0-23 hour into 1-12 with an AM/PM flag (0 = 12 AM, 12 = 12 PM).</summary>
        public static int To12Hour(int hours, out bool isPm)
        {
            isPm = hours % 24 >= 12;
            var twelve = hours % 12;
            return twelve == 0 ? 12 : twelve;
        }

        public static void Split(int totalMinutes, out int hours, out int minutes)
        {
            hours = totalMinutes / MinutesPerHour;
            minutes = totalMinutes % MinutesPerHour;
        }
    }
}
