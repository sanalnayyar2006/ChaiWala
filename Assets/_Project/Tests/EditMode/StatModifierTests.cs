using System.Collections.Generic;
using ChaiWala.Gameplay.Stats;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    public sealed class StatModifierTests
    {
        private static List<string> Errors(StatModifier modifier)
        {
            var errors = new List<string>();
            modifier.CollectErrors("effect", errors);
            return errors;
        }

        [Test]
        public void ValidModifiers_HaveNoErrors()
        {
            CollectionAssert.IsEmpty(Errors(new StatModifier(StatType.BrewSpeed, StatOperation.Multiply, 1.2f)));
            CollectionAssert.IsEmpty(Errors(new StatModifier(StatType.Seats, StatOperation.Add, -1f)));
        }

        [TestCase(0f)]
        [TestCase(-1f)]
        public void NonPositiveMultiplier_IsReported(float value)
        {
            Assert.AreEqual(1, Errors(new StatModifier(StatType.BrewSpeed, StatOperation.Multiply, value)).Count);
        }

        [TestCase(float.NaN)]
        [TestCase(float.PositiveInfinity)]
        public void NonFiniteValue_IsReported(float value)
        {
            Assert.AreEqual(1, Errors(new StatModifier(StatType.Seats, StatOperation.Add, value)).Count);
        }

        [Test]
        public void UnknownEnumValues_AreReported()
        {
            Assert.AreEqual(2, Errors(new StatModifier((StatType)999, (StatOperation)999, 1f)).Count);
        }
    }
}
