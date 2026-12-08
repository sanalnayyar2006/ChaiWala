using System;
using ChaiWala.Gameplay.Rush;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaiWala.UI.Summary
{
    /// <summary>End-of-day panel with the day's results and a button to start the next day.</summary>
    [DisallowMultipleComponent]
    public sealed class DaySummaryView : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private TMP_Text _servedText;
        [SerializeField] private TMP_Text _lostText;
        [SerializeField] private TMP_Text _missedText;
        [SerializeField] private TMP_Text _coinsText;
        [SerializeField] private Button _nextDayButton;
        [SerializeField] private string _titleFormat = "Day {0} done";
        [SerializeField] private string _servedFormat = "Served: {0}";
        [SerializeField] private string _lostFormat = "Left waiting: {0}";
        [SerializeField] private string _missedFormat = "Walked past: {0}";
        [SerializeField] private string _coinsFormat = "Coins earned: {0:N0}";

        public event Action NextDayClicked;

        public void Show(DaySummary summary)
        {
            _titleText.text = string.Format(_titleFormat, summary.Day);
            _servedText.text = string.Format(_servedFormat, summary.Served);
            _lostText.text = string.Format(_lostFormat, summary.Lost);
            _missedText.text = string.Format(_missedFormat, summary.Missed);
            _coinsText.text = string.Format(_coinsFormat, summary.CoinsEarned);
            _panel.SetActive(true);
        }

        public void Hide() => _panel.SetActive(false);

        private void OnEnable() => _nextDayButton.onClick.AddListener(HandleNextDayClicked);

        private void OnDisable() => _nextDayButton.onClick.RemoveListener(HandleNextDayClicked);

        private void HandleNextDayClicked() => NextDayClicked?.Invoke();
    }
}
