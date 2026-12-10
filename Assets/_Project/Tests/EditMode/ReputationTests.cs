using System.Collections.Generic;
using ChaiWala.Gameplay.Reputation;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    public sealed class ReputationTests
    {
        private const float Tolerance = 1e-4f;

        private RushTestContent _content;
        private ReputationConfig _config;

        [SetUp]
        public void SetUp()
        {
            _content = new RushTestContent();
            _config = _content.Reputation();
        }

        [TearDown]
        public void TearDown() => _content.DestroyAll();

        [TestCase(CustomerOutcome.Served, 1f, 5f)]
        [TestCase(CustomerOutcome.Served, 0.66f, 5f)]
        [TestCase(CustomerOutcome.Served, 0.5f, 4f)]
        [TestCase(CustomerOutcome.Served, 0.33f, 4f)]
        [TestCase(CustomerOutcome.Served, 0.1f, 3f)]
        [TestCase(CustomerOutcome.WalkedPast, 0f, 2f)]
        [TestCase(CustomerOutcome.LeftWaiting, 0f, 1f)]
        public void Rate_UsesOutcomeAndPatience(CustomerOutcome outcome, float patience, float expected)
        {
            Assert.AreEqual(expected, _config.Rate(outcome, patience), Tolerance);
        }

        [Test]
        public void DefaultConfig_IsValid()
        {
            var errors = new List<string>();
            _config.CollectErrors(errors);
            Assert.IsEmpty(errors, string.Join("\n", errors));
        }

        [Test]
        public void NewGame_StartsAtStartingStars()
        {
            var service = new ReputationService(_config);

            Assert.AreEqual(3f, service.Stars, Tolerance);
            Assert.IsEmpty(service.Days);
        }

        [Test]
        public void Stars_AverageRecordedDays()
        {
            var service = new ReputationService(_config);
            var raised = new List<float>();
            service.Changed += raised.Add;

            service.RecordDay(5f, 10);
            service.RecordDay(4f, 8);

            Assert.AreEqual(4.5f, service.Stars, Tolerance);
            CollectionAssert.AreEqual(new[] { 5f, 4.5f }, raised);
        }

        [Test]
        public void Stars_KeepOnlyTheLastSevenDays()
        {
            var service = new ReputationService(_config);
            service.RecordDay(1f, 1);
            for (var day = 0; day < 7; day++)
            {
                service.RecordDay(5f, 1);
            }

            Assert.AreEqual(7, service.Days.Count);
            Assert.AreEqual(5f, service.Stars, Tolerance, "The oldest day dropped out of the window.");
        }

        [Test]
        public void DayWithNoCustomers_IsNotRecorded()
        {
            var service = new ReputationService(_config);
            var changed = 0;
            service.Changed += _ => changed++;

            service.RecordDay(0f, 0);

            Assert.IsEmpty(service.Days);
            Assert.AreEqual(0, changed);
        }

        [Test]
        public void Restore_DropsInvalidValues_AndKeepsTheNewestWindow()
        {
            var service = new ReputationService(_config);

            service.Restore(new[] { 9f, float.NaN, -1f, 1f, 2f, 3f, 4f, 5f, 5f, 5f, 5f });

            Assert.AreEqual(7, service.Days.Count);
            Assert.AreEqual(2f, service.Days[0], Tolerance);
        }
    }
}
