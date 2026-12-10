using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Reputation;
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

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Hud");
            _coins = CreateText("Coins");
            _clock = CreateText("Clock");
            _day = CreateText("Day");
            _reputationText = CreateText("Reputation");
            _view = _root.AddComponent<HudView>();
            SerializedTestUtility.Set(_view, "_coinsText", p => p.objectReferenceValue = _coins);
            SerializedTestUtility.Set(_view, "_clockText", p => p.objectReferenceValue = _clock);
            SerializedTestUtility.Set(_view, "_dayText", p => p.objectReferenceValue = _day);
            SerializedTestUtility.Set(_view, "_reputationText", p => p.objectReferenceValue = _reputationText);
            SerializedTestUtility.Set(_view, "_reputationFormat", p => p.stringValue = "{0:0.0} stars");
            SerializedTestUtility.Set(_view, "_coinsFormat", p => p.stringValue = "{0} coins");
            SerializedTestUtility.Set(_view, "_clockFormat", p => p.stringValue = "{0:00}:{1:00}");
            SerializedTestUtility.Set(_view, "_dayFormat", p => p.stringValue = "Day {0}");

            _wallet = new CoinWallet(200);
            _gameClock = new FakeGameClock { TimeOfDayHours = 8f };
            _content = new RushTestContent();
            _reputation = new ReputationService(_content.Reputation());
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root);
            _content.DestroyAll();
        }

        [Test]
        public void Constructor_ShowsCurrentValues()
        {
            using var presenter = new HudPresenter(_view, _wallet, _gameClock, _reputation);

            Assert.AreEqual("200 coins", _coins.text);
            Assert.AreEqual("08:00", _clock.text);
            Assert.AreEqual("Day 0", _day.text);
            Assert.AreEqual("3.0 stars", _reputationText.text, "New game shows the starting reputation.");
        }

        [Test]
        public void ReputationChange_UpdatesStars()
        {
            using var presenter = new HudPresenter(_view, _wallet, _gameClock, _reputation);

            _reputation.RecordDay(4.5f, 10);

            Assert.AreEqual("4.5 stars", _reputationText.text);
        }

        [Test]
        public void WalletChange_UpdatesCoins()
        {
            using var presenter = new HudPresenter(_view, _wallet, _gameClock, _reputation);

            _wallet.Add(15);

            Assert.AreEqual("215 coins", _coins.text);
        }

        [Test]
        public void DayStarted_UpdatesDay()
        {
            using var presenter = new HudPresenter(_view, _wallet, _gameClock, _reputation);

            _gameClock.StartNextDay();

            Assert.AreEqual("Day 1", _day.text);
        }

        [Test]
        public void Tick_ShowsTimeToTheMinute()
        {
            using var presenter = new HudPresenter(_view, _wallet, _gameClock, _reputation);

            _gameClock.TimeOfDayHours = 9.25f;
            presenter.Tick();

            Assert.AreEqual("09:15", _clock.text);
        }

        [Test]
        public void Dispose_StopsUpdates()
        {
            var presenter = new HudPresenter(_view, _wallet, _gameClock, _reputation);

            presenter.Dispose();
            _wallet.Add(15);

            Assert.AreEqual("200 coins", _coins.text);
        }

        private TMP_Text CreateText(string name)
        {
            var child = new GameObject(name);
            child.transform.SetParent(_root.transform);
            return child.AddComponent<TextMeshProUGUI>();
        }
    }
}
