using System;
using System.Collections.Generic;
using ChaiWala.Gameplay.Upgrades;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    public sealed class UpgradeCurveTests
    {
        private static List<string> Errors(UpgradeCurve curve)
        {
            var errors = new List<string>();
            curve.CollectErrors("curve", errors);
            return errors;
        }

        [Test]
        public void CostToReach_FollowsBaseTimesGrowth()
        {
            var curve = new UpgradeCurve(100, 1.5f, 5);

            Assert.AreEqual(100, curve.CostToReach(2));
            Assert.AreEqual(150, curve.CostToReach(3));
            Assert.AreEqual(225, curve.CostToReach(4));
            Assert.AreEqual(338, curve.CostToReach(5));
        }

        [TestCase(1)]
        [TestCase(0)]
        [TestCase(6)]
        public void CostToReach_OutOfRange_Throws(int level)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new UpgradeCurve(100, 1.5f, 5).CostToReach(level));
        }

        [Test]
        public void CostToReach_HugeValue_Saturates()
        {
            Assert.AreEqual(long.MaxValue, new UpgradeCurve(long.MaxValue / 2, 10f, 100).CostToReach(100));
        }

        [Test]
        public void ValidCurves_HaveNoErrors()
        {
            CollectionAssert.IsEmpty(Errors(new UpgradeCurve(100, 1.15f, 10)));
            CollectionAssert.IsEmpty(Errors(new UpgradeCurve(0, 1f, 1)));
        }

        [Test]
        public void InvalidCurve_IsReported()
        {
            Assert.AreEqual(2, Errors(new UpgradeCurve(0, 0.5f, 0)).Count);
            Assert.AreEqual(1, Errors(new UpgradeCurve(0, 1.2f, 5)).Count);
            Assert.AreEqual(1, Errors(new UpgradeCurve(10, float.NaN, 5)).Count);
        }
    }
}
