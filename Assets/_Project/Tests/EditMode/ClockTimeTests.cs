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

        [Test]
        public void Split_ReturnsHoursAndMinutes()
        {
            ClockTime.Split(605, out var hours, out var minutes);

            Assert.AreEqual(10, hours);
            Assert.AreEqual(5, minutes);
        }
    }
}
