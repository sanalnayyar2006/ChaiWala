using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaiWala.UI.Hud
{
    /// <summary>Screen layer during play: coins, reputation, day and time, pause, and the Upgrades button with its badge.</summary>
    [DisallowMultipleComponent]
    public sealed class HudView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _coinsText;
        [SerializeField, Tooltip("Scaled up briefly when coins land.")] private RectTransform _coinPill;
        [SerializeField, Min(1f)] private float _bumpScale = 1.12f;
        [SerializeField, Min(0.01f)] private float _bumpSeconds = 0.2f;
        [SerializeField] private TMP_Text _reputationText;
        [SerializeField] private TMP_Text _clockText;
        [SerializeField] private TMP_Text _dayText;
        [SerializeField] private Button _upgradesButton;
        [SerializeField] private Button _pauseButton;
        [SerializeField, Tooltip("Shown on the Upgrades button while any upgrade is affordable.")] private GameObject _upgradesBadge;
        [SerializeField] private TMP_Text _upgradesBadgeText;
        [SerializeField] private string _coinsFormat = "{0:N0}";
        [Tooltip("{0} = reputation stars.")]
        [SerializeField] private string _reputationFormat = "{0:0.0}";
        [Tooltip("{0} = hours (1-12), {1} = minutes, {2} = AM or PM text.")]
        [SerializeField] private string _clockFormat = "{0}:{1:00} {2}";
        [SerializeField] private string _amText = "AM";
        [SerializeField] private string _pmText = "PM";
        [SerializeField] private string _dayFormat = "Day {0}";

        private float _bumpLeft;

        public event Action UpgradesClicked;

        public event Action PauseClicked;

        public void SetCoins(long coins) => _coinsText.text = string.Format(_coinsFormat, coins);

        public void BumpCoins() => _bumpLeft = _bumpSeconds;

        public void SetReputation(float stars) => _reputationText.text = string.Format(_reputationFormat, stars);

        /// <param name="hours">0-23.</param>
        public void SetTime(int hours, int minutes)
        {
            var twelve = ClockTime.To12Hour(hours, out var isPm);
            _clockText.text = string.Format(_clockFormat, twelve, minutes, isPm ? _pmText : _amText);
        }

        public void SetAffordableUpgrades(int count)
        {
            _upgradesBadge.SetActive(count > 0);
            _upgradesBadgeText.text = count.ToString();
        }

        public void SetDay(int day) => _dayText.text = string.Format(_dayFormat, day);

        private void Update()
        {
            if (_bumpLeft <= 0f)
            {
                return;
            }

            _bumpLeft = Mathf.Max(0f, _bumpLeft - Time.unscaledDeltaTime);
            _coinPill.localScale = Vector3.one * Mathf.Lerp(1f, _bumpScale, _bumpLeft / _bumpSeconds);
        }

        private void OnEnable()
        {
            if (_pauseButton != null)
            {
                _pauseButton.onClick.AddListener(HandlePauseClicked);
            }

            if (_upgradesButton != null)
            {
                _upgradesButton.onClick.AddListener(HandleUpgradesClicked);
            }
        }

        private void OnDisable()
        {
            if (_pauseButton != null)
            {
                _pauseButton.onClick.RemoveListener(HandlePauseClicked);
            }

            if (_upgradesButton != null)
            {
                _upgradesButton.onClick.RemoveListener(HandleUpgradesClicked);
            }
        }

        private void HandlePauseClicked() => PauseClicked?.Invoke();

        private void HandleUpgradesClicked() => UpgradesClicked?.Invoke();
    }
}
