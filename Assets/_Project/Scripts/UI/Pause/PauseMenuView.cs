using System;
using UnityEngine;
using UnityEngine.UI;

namespace ChaiWala.UI.Pause
{
    /// <summary>Pause menu: resume, settings, or back to the main menu.</summary>
    [DisallowMultipleComponent]
    public sealed class PauseMenuView : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private Button _resumeButton;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _mainMenuButton;

        public event Action ResumeClicked;

        public event Action SettingsClicked;

        public event Action MainMenuClicked;

        public bool IsOpen => _panel.activeSelf;

        public void Show() => _panel.SetActive(true);

        public void Hide() => _panel.SetActive(false);

        private void OnEnable()
        {
            _resumeButton.onClick.AddListener(HandleResumeClicked);
            _settingsButton.onClick.AddListener(HandleSettingsClicked);
            _mainMenuButton.onClick.AddListener(HandleMainMenuClicked);
        }

        private void OnDisable()
        {
            _resumeButton.onClick.RemoveListener(HandleResumeClicked);
            _settingsButton.onClick.RemoveListener(HandleSettingsClicked);
            _mainMenuButton.onClick.RemoveListener(HandleMainMenuClicked);
        }

        private void HandleResumeClicked() => ResumeClicked?.Invoke();

        private void HandleSettingsClicked() => SettingsClicked?.Invoke();

        private void HandleMainMenuClicked() => MainMenuClicked?.Invoke();
    }
}
