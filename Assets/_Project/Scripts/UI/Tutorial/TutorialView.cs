using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaiWala.UI.Tutorial
{
    /// <summary>The tutorial's on-screen pieces: a step prompt with Skip, a pointer in the world, and an info card with OK.</summary>
    [DisallowMultipleComponent]
    public sealed class TutorialView : MonoBehaviour
    {
        [SerializeField] private GameObject _promptPanel;
        [SerializeField] private TMP_Text _promptText;
        [SerializeField] private Button _skipButton;
        [Tooltip("A marker in the world, moved onto the thing to tap.")]
        [SerializeField] private GameObject _pointer;
        [SerializeField] private GameObject _cardPanel;
        [SerializeField] private TMP_Text _cardText;
        [SerializeField] private Button _okButton;

        public event Action SkipClicked;

        public event Action OkClicked;

        public void ShowPrompt(string text, Vector3 pointerPosition)
        {
            _promptText.text = text;
            _promptPanel.SetActive(true);
            _pointer.transform.position = pointerPosition;
            _pointer.SetActive(true);
        }

        public void HidePrompt()
        {
            _promptPanel.SetActive(false);
            _pointer.SetActive(false);
        }

        public void ShowCard(string text)
        {
            _cardText.text = text;
            _cardPanel.SetActive(true);
        }

        public void HideCard() => _cardPanel.SetActive(false);

        private void OnEnable()
        {
            _skipButton.onClick.AddListener(HandleSkipClicked);
            _okButton.onClick.AddListener(HandleOkClicked);
        }

        private void OnDisable()
        {
            _skipButton.onClick.RemoveListener(HandleSkipClicked);
            _okButton.onClick.RemoveListener(HandleOkClicked);
        }

        private void HandleSkipClicked() => SkipClicked?.Invoke();

        private void HandleOkClicked() => OkClicked?.Invoke();
    }
}
