using System;
using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Idle;
using ChaiWala.Gameplay.Reputation;
using ChaiWala.Gameplay.Staff;
using NUnit.Framework;
using UnityEngine;

namespace ChaiWala.Tests.EditMode
{
    public sealed class IdleIncomeTests
    {
        private const long RatePerHour = 60;
        private const float CapHours = 8f;
        private const float NeutralStars = 3f;

        private static readonly DateTime Start = new(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc);

        private ContentTestUtility _content;
        private RushTestContent _rushContent;
        private EconomyConfig _economy;
        private ReputationService _reputation;
        private CoinWallet _wallet;
        private DateTime _now;

        [SetUp]
        public void SetUp()
        {
            _content = new ContentTestUtility();
            _rushContent = new RushTestContent();
            _economy = ScriptableObject.CreateInstance<EconomyConfig>();
            SerializedTestUtility.Set(_economy, "_idleBaseCoinsPerHour", p => p.longValue = RatePerHour);
            SerializedTestUtility.Set(_economy, "_idleCapHours", p => p.floatValue = CapHours);
            _reputation = new ReputationService(_rushContent.Reputation());
            _wallet = new CoinWallet(0);
            _now = Start;
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_economy);
            _content.DestroyAll();
            _rushContent.DestroyAll();
        }

        private IdleIncomeService Create(int hired, DateTime? awaySince)
        {
            return new IdleIncomeService(_economy, _wallet, _reputation, new FakeStaffRoster(_content, hired), NeutralStars, () => _now, awaySince);
        }

        [Test]
        public void Collect_PaysRateTimesHoursTimesStaff_AtNeutralReputation()
        {
            var income = Create(2, Start);
            _now = Start.AddHours(2);

            income.Collect();

            Assert.AreEqual(RatePerHour * 2 * 2, _wallet.Balance);
            Assert.AreEqual(TimeSpan.FromHours(2), income.TakePending()?.Away);
            Assert.IsNull(income.TakePending(), "Earnings are handed out once.");
        }

        [Test]
        public void Collect_NoStaffHired_PaysNothing()
        {
            var income = Create(0, Start);
            _now = Start.AddHours(3);

            income.Collect();

            Assert.AreEqual(0, _wallet.Balance);
            Assert.IsNull(income.TakePending());
        }

        [Test]
        public void Collect_PaysAtMostTheCap()
        {
            var income = Create(1, Start);
            _now = Start.AddDays(3);

            income.Collect();

            Assert.AreEqual((long)(RatePerHour * CapHours), _wallet.Balance);
        }

        [Test]
        public void Collect_ClockSetBackwards_PaysNothing()
        {
            var income = Create(1, Start);
            _now = Start.AddHours(-5);

            income.Collect();

            Assert.AreEqual(0, _wallet.Balance);
        }

        [Test]
        public void Collect_ScalesWithReputation()
        {
            _reputation.RecordDay(5f, 1);
            var income = Create(1, Start);
            _now = Start.AddHours(1);

            income.Collect();

            Assert.AreEqual((long)(RatePerHour * _reputation.Stars / NeutralStars), _wallet.Balance);
        }

        [Test]
        public void MarkAway_ThenCollect_PaysOnlyTheTimeAway_AndOnlyOnce()
        {
            var income = Create(1, null);
            income.Collect();
            Assert.AreEqual(0, _wallet.Balance, "A new game has nothing to collect.");

            income.MarkAway();
            _now = Start.AddHours(1);
            var raised = 0;
            income.Earned += _ => raised++;
            income.Collect();
            income.Collect();

            Assert.AreEqual(RatePerHour, _wallet.Balance);
            Assert.AreEqual(1, raised);
        }
    }
}
