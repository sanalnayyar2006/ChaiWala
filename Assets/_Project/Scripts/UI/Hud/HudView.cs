using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaiWala.UI.Hud
{
    /// <summary>Top bar during play: coins, reputation, in-game time and day number.</summary>
    [DisallowMultipleComponent]
    public sealed class HudView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _coinsText;
        [SerializeField] private TMP_Text _reputationText;
        [SerializeField] private TMP_Text _clockText;
        [SerializeField] private TMP_Text _dayText;
        [SerializeField] private Button _upgradesButton;
        [SerializeField] private Button _pauseButton;
        [SerializeField] private string _coinsFormat = "{0:N0}";
        [Tooltip("{0} = reputation stars.")]
        [SerializeField] private string _reputationFormat = "{0:0.0} stars";
        [Tooltip("{0} = hours, {1} = minutes.")]
        [SerializeField] private string _clockFormat = "{0:00}:{1:00}";
        [SerializeField] private string _dayFormat = "Day {0}";

        public event Action UpgradesClicked;

        public event Action PauseClicked;

        public void SetCoins(long coins) => _coinsText.text = string.Format(_coinsFormat, coins);

        public void SetReputation(float stars) => _reputationText.text = string.Format(_reputationFormat, stars);

        public void SetTime(int hours, int minutes) => _clockText.text = string.Format(_clockFormat, hours, minutes);

        public void SetDay(int day) => _dayText.text = string.Format(_dayFormat, day);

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
