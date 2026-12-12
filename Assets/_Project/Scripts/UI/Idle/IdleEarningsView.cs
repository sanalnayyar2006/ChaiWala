using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaiWala.UI.Idle
{
    /// <summary>"While you were away" popup: how long, how many coins, and an OK button.</summary>
    [DisallowMultipleComponent]
    public sealed class IdleEarningsView : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private TMP_Text _messageText;
        [SerializeField] private Button _okButton;
        [Tooltip("{0} = hours away, {1} = minutes away, {2} = coins earned.")]
        [SerializeField] private string _messageFormat = "While you were away ({0}h {1}m)\nthe stall earned {2:N0} coins";

        public event Action OkClicked;

        public void Show(TimeSpan away, long coins)
        {
            _messageText.text = string.Format(_messageFormat, (int)away.TotalHours, away.Minutes, coins);
            _panel.SetActive(true);
        }

        public void Hide() => _panel.SetActive(false);

        private void OnEnable() => _okButton.onClick.AddListener(HandleOkClicked);

        private void OnDisable() => _okButton.onClick.RemoveListener(HandleOkClicked);

        private void HandleOkClicked() => OkClicked?.Invoke();
    }
}
