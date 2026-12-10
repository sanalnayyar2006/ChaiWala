using System;
using UnityEngine;
using UnityEngine.UI;

namespace ChaiWala.UI.Common
{
    /// <summary>Yes/no popup. The question text is authored in the scene.</summary>
    [DisallowMultipleComponent]
    public sealed class ConfirmDialogView : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private Button _confirmButton;
        [SerializeField] private Button _cancelButton;

        public event Action Confirmed;

        public event Action Cancelled;

        public bool IsOpen => _panel.activeSelf;

        public void Show() => _panel.SetActive(true);

        public void Hide() => _panel.SetActive(false);

        private void OnEnable()
        {
            _confirmButton.onClick.AddListener(HandleConfirmed);
            _cancelButton.onClick.AddListener(HandleCancelled);
        }

        private void OnDisable()
        {
            _confirmButton.onClick.RemoveListener(HandleConfirmed);
            _cancelButton.onClick.RemoveListener(HandleCancelled);
        }

        private void HandleConfirmed() => Confirmed?.Invoke();

        private void HandleCancelled() => Cancelled?.Invoke();
    }
}
