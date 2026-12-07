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

        public event Action PlayClicked;

        public void SetInteractable(bool interactable)
        {
            _playButton.interactable = interactable;
        }

        private void OnEnable()
        {
            _playButton.onClick.AddListener(HandlePlayClicked);
        }

        private void OnDisable()
        {
            _playButton.onClick.RemoveListener(HandlePlayClicked);
        }

        private void HandlePlayClicked()
        {
            PlayClicked?.Invoke();
        }
    }
}
