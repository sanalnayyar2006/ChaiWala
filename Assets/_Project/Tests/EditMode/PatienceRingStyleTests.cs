using ChaiWala.UI.Rush;
using NUnit.Framework;
using UnityEngine;

namespace ChaiWala.Tests.EditMode
{
    public sealed class PatienceRingStyleTests
    {
        private readonly PatienceRingStyle _style = new(0.5f, 0.25f, Color.green, Color.yellow, Color.red);

        [TestCase(1f, 0f, 1f, 0f)]
        [TestCase(0.5f, 0f, 1f, 0f)]
        [TestCase(0.49f, 1f, 0.92f, 0.016f)]
        [TestCase(0.25f, 1f, 0.92f, 0.016f)]
        [TestCase(0.24f, 1f, 0f, 0f)]
        public void ColorFor_UsesTheBandTheFractionFallsIn(float fraction, float r, float g, float b)
        {
            var color = _style.ColorFor(fraction);
            Assert.AreEqual(r, color.r, 0.01f);
            Assert.AreEqual(g, color.g, 0.01f);
            Assert.AreEqual(b, color.b, 0.01f);
        }

        [Test]
        public void IsLow_OnlyBelowTheLowThreshold()
        {
            Assert.IsFalse(_style.IsLow(0.25f));
            Assert.IsTrue(_style.IsLow(0.24f));
        }
    }
}
