using System;
using ChaiWala.Gameplay.Rush;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaiWala.UI.Summary
{
    /// <summary>End-of-day panel with the day's results, its rating, the reputation change and a button to start the next day.</summary>
    [DisallowMultipleComponent]
    public sealed class DaySummaryView : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private TMP_Text _servedText;
        [SerializeField] private TMP_Text _lostText;
        [SerializeField] private TMP_Text _missedText;
        [SerializeField] private TMP_Text _coinsText;
        [SerializeField] private TMP_Text _ratingText;
        [SerializeField] private TMP_Text _reputationText;
        [SerializeField] private Button _nextDayButton;
        [SerializeField] private Button _upgradesButton;
        [SerializeField] private string _titleFormat = "Day {0} done";
        [SerializeField] private string _servedFormat = "Served: {0}";
        [SerializeField] private string _lostFormat = "Left waiting: {0}";
        [SerializeField] private string _missedFormat = "Walked past: {0}";
        [SerializeField] private string _coinsFormat = "Coins earned: {0:N0}";
        [Tooltip("{0} = the day's average stars.")]
        [SerializeField] private string _ratingFormat = "Today's rating: {0:0.0} stars";
        [SerializeField] private string _noRatingText = "Today's rating: none";
        [Tooltip("{0} = reputation after the day, {1} = change.")]
        [SerializeField] private string _reputationFormat = "Reputation: {0:0.0} stars ({1:+0.0;-0.0;+0.0})";

        public event Action NextDayClicked;

        public event Action UpgradesClicked;

        /// <param name="reputationBefore">Stars before this day was recorded.</param>
        /// <param name="reputationAfter">Stars after.</param>
        public void Show(DaySummary summary, float reputationBefore, float reputationAfter)
        {
            _ratingText.text = summary.RatedCustomers > 0 ? string.Format(_ratingFormat, summary.Rating) : _noRatingText;
            _reputationText.text = string.Format(_reputationFormat, reputationAfter, reputationAfter - reputationBefore);
            _titleText.text = string.Format(_titleFormat, summary.Day);
            _servedText.text = string.Format(_servedFormat, summary.Served);
            _lostText.text = string.Format(_lostFormat, summary.Lost);
            _missedText.text = string.Format(_missedFormat, summary.Missed);
            _coinsText.text = string.Format(_coinsFormat, summary.CoinsEarned);
            _panel.SetActive(true);
        }

        public void Hide() => _panel.SetActive(false);

        private void OnEnable()
        {
            _nextDayButton.onClick.AddListener(HandleNextDayClicked);
            _upgradesButton.onClick.AddListener(HandleUpgradesClicked);
        }

        private void OnDisable()
        {
            _nextDayButton.onClick.RemoveListener(HandleNextDayClicked);
            _upgradesButton.onClick.RemoveListener(HandleUpgradesClicked);
        }

        private void HandleNextDayClicked() => NextDayClicked?.Invoke();

        private void HandleUpgradesClicked() => UpgradesClicked?.Invoke();
    }
}
