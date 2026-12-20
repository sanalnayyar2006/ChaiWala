using ChaiWala.Gameplay.Economy;
using System;
using ChaiWala.Gameplay.Reputation;
using ChaiWala.Gameplay.Upgrades;
using ChaiWala.UI.Hud;
using NUnit.Framework;
using TMPro;
using UnityEngine;

namespace ChaiWala.Tests.EditMode
{
    public sealed class HudPresenterTests
    {
        private GameObject _root;
        private HudView _view;
        private TMP_Text _coins;
        private TMP_Text _clock;
        private TMP_Text _day;
        private CoinWallet _wallet;
        private FakeGameClock _gameClock;
        private TMP_Text _reputationText;
        private RushTestContent _content;
        private ReputationService _reputation;
        private FakeAffordableUpgrades _affordable;
        private GameObject _badge;
        private TMP_Text _badgeText;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Hud");
            _coins = CreateText("Coins");
            _clock = CreateText("Clock");
            _day = CreateText("Day");
            _reputationText = CreateText("Reputation");
            _badgeText = CreateText("Badge");
            _badge = _badgeText.gameObject;
            _view = _root.AddComponent<HudView>();
            SerializedTestUtility.Set(_view, "_upgradesBadge", p => p.objectReferenceValue = _badge);
            SerializedTestUtility.Set(_view, "_upgradesBadgeText", p => p.objectReferenceValue = _badgeText);
            SerializedTestUtility.Set(_view, "_coinsText", p => p.objectReferenceValue = _coins);
            SerializedTestUtility.Set(_view, "_clockText", p => p.objectReferenceValue = _clock);
            SerializedTestUtility.Set(_view, "_dayText", p => p.objectReferenceValue = _day);
            SerializedTestUtility.Set(_view, "_reputationText", p => p.objectReferenceValue = _reputationText);
            SerializedTestUtility.Set(_view, "_reputationFormat", p => p.stringValue = "{0:0.0} stars");
            SerializedTestUtility.Set(_view, "_coinsFormat", p => p.stringValue = "{0} coins");
            SerializedTestUtility.Set(_view, "_clockFormat", p => p.stringValue = "{0}:{1:00} {2}");
            SerializedTestUtility.Set(_view, "_dayFormat", p => p.stringValue = "Day {0}");

            _wallet = new CoinWallet(200);
            _gameClock = new FakeGameClock { TimeOfDayHours = 8f };
            _content = new RushTestContent();
            _reputation = new ReputationService(_content.Reputation());
            _affordable = new FakeAffordableUpgrades();
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_root);
            _content.DestroyAll();
        }

        [Test]
        public void Constructor_ShowsCurrentValues()
        {
            using var presenter = new HudPresenter(_view, _wallet, _gameClock, _reputation, _affordable);

            Assert.AreEqual("200 coins", _coins.text);
            Assert.AreEqual("8:00 AM", _clock.text);
            Assert.IsFalse(_badge.activeSelf, "No affordable upgrades, no badge.");
            Assert.AreEqual("Day 0", _day.text);
            Assert.AreEqual("3.0 stars", _reputationText.text, "New game shows the starting reputation.");
        }

        [Test]
        public void ReputationChange_UpdatesStars()
        {
            using var presenter = new HudPresenter(_view, _wallet, _gameClock, _reputation, _affordable);

            _reputation.RecordDay(4.5f, 10);

            Assert.AreEqual("4.5 stars", _reputationText.text);
        }

        [Test]
        public void WalletChange_UpdatesCoins()
        {
            using var presenter = new HudPresenter(_view, _wallet, _gameClock, _reputation, _affordable);

            _wallet.Add(15);

            Assert.AreEqual("215 coins", _coins.text);
        }

        [Test]
        public void DayStarted_UpdatesDay()
        {
            using var presenter = new HudPresenter(_view, _wallet, _gameClock, _reputation, _affordable);

            _gameClock.StartNextDay();

            Assert.AreEqual("Day 1", _day.text);
        }

        [Test]
        public void Tick_ShowsTimeToTheMinute()
        {
            using var presenter = new HudPresenter(_view, _wallet, _gameClock, _reputation, _affordable);

            _gameClock.TimeOfDayHours = 13.25f;
            presenter.Tick();

            Assert.AreEqual("1:15 PM", _clock.text);
        }

        [Test]
        public void DeferredCoins_StayHiddenUntilReleased()
        {
            using var presenter = new HudPresenter(_view, _wallet, _gameClock, _reputation, _affordable);

            _wallet.Add(15);
            presenter.DeferCoins(15);
            Assert.AreEqual("200 coins", _coins.text, "Coins still flying are not counted yet.");

            _wallet.TrySpend(50);
            Assert.AreEqual("150 coins", _coins.text, "Spending while coins fly shows at once.");

            presenter.ReleaseCoins(15);
            Assert.AreEqual("165 coins", _coins.text);
        }

        [Test]
        public void AffordableChange_ShowsTheCountOnTheBadge()
        {
            using var presenter = new HudPresenter(_view, _wallet, _gameClock, _reputation, _affordable);

            _affordable.Set(2);
            Assert.IsTrue(_badge.activeSelf);
            Assert.AreEqual("2", _badgeText.text);

            _affordable.Set(0);
            Assert.IsFalse(_badge.activeSelf);
        }

        [Test]
        public void Dispose_StopsUpdates()
        {
            var presenter = new HudPresenter(_view, _wallet, _gameClock, _reputation, _affordable);

            presenter.Dispose();
            _wallet.Add(15);

            Assert.AreEqual("200 coins", _coins.text);
        }

        private sealed class FakeAffordableUpgrades : IAffordableUpgrades
        {
            public int Count { get; private set; }

            public event Action<int> Changed;

            public void Set(int count)
            {
                Count = count;
                Changed?.Invoke(count);
            }
        }

        private TMP_Text CreateText(string name)
        {
            var child = new GameObject(name);
            child.transform.SetParent(_root.transform);
            return child.AddComponent<TextMeshProUGUI>();
        }
    }
}
