using System;
using UnityEngine;
using UnityEngine.UI;

namespace ChaiWala.UI.MainMenu
{
    /// <summary>Main menu visuals and input only. Logic lives in <see cref="MainMenuPresenter"/>.</summary>
    [DisallowMultipleComponent]
    public sealed class MainMenuView : MonoBehaviour
    {
        [SerializeField] private Button _playButton;
        [SerializeField] private Button _settingsButton;

        public event Action PlayClicked;

        public event Action SettingsClicked;

        public void SetInteractable(bool interactable)
        {
            _playButton.interactable = interactable;
        }

        private void OnEnable()
        {
            _playButton.onClick.AddListener(HandlePlayClicked);
            _settingsButton.onClick.AddListener(HandleSettingsClicked);
        }

        private void OnDisable()
        {
            _playButton.onClick.RemoveListener(HandlePlayClicked);
            _settingsButton.onClick.RemoveListener(HandleSettingsClicked);
        }

        private void HandleSettingsClicked() => SettingsClicked?.Invoke();

        private void HandlePlayClicked()
        {
            PlayClicked?.Invoke();
        }
    }
}
