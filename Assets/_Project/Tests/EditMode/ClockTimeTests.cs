using ChaiWala.UI.Hud;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    public sealed class ClockTimeTests
    {
        [TestCase(8f, 480)]
        [TestCase(8.5f, 510)]
        [TestCase(9.999f, 599)]
        public void ToTotalMinutes_FloorsToWholeMinutes(float hours, int expected)
        {
            Assert.AreEqual(expected, ClockTime.ToTotalMinutes(hours));
        }

        [TestCase(0, 12, false)]
        [TestCase(8, 8, false)]
        [TestCase(11, 11, false)]
        [TestCase(12, 12, true)]
        [TestCase(13, 1, true)]
        [TestCase(23, 11, true)]
        public void To12Hour_MapsToTwelveHourClock(int hours, int expected, bool expectedPm)
        {
            Assert.AreEqual(expected, ClockTime.To12Hour(hours, out var isPm));
            Assert.AreEqual(expectedPm, isPm);
        }

        [Test]
        public void Split_ReturnsHoursAndMinutes()
        {
            ClockTime.Split(605, out var hours, out var minutes);

            Assert.AreEqual(10, hours);
            Assert.AreEqual(5, minutes);
        }
    }
}
