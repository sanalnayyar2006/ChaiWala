using System.Collections.Generic;
using ChaiWala.Gameplay.Economy;
using NUnit.Framework;
using UnityEngine;

namespace ChaiWala.Tests.EditMode
{
    public sealed class EconomyConfigTests
    {
        private EconomyConfig _config;

        [SetUp]
        public void SetUp() => _config = ScriptableObject.CreateInstance<EconomyConfig>();

        [TearDown]
        public void TearDown() => Object.DestroyImmediate(_config);

        private List<string> Errors()
        {
            var errors = new List<string>();
            _config.CollectErrors(errors);
            return errors;
        }

        [Test]
        public void Defaults_AreValid()
        {
            CollectionAssert.IsEmpty(Errors());
        }

        [Test]
        public void NegativeValues_AreReported()
        {
            SerializedTestUtility.Set(_config, "_startingCoins", p => p.longValue = -1);
            SerializedTestUtility.Set(_config, "_idleBaseCoinsPerHour", p => p.longValue = -1);
            Assert.AreEqual(2, Errors().Count);
        }

        [TestCase(0f)]
        [TestCase(float.NaN)]
        public void NonPositiveIdleCap_IsReported(float hours)
        {
            SerializedTestUtility.Set(_config, "_idleCapHours", p => p.floatValue = hours);
            Assert.AreEqual(1, Errors().Count);
        }
    }
}
