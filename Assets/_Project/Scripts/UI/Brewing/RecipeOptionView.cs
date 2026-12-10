using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaiWala.UI.Brewing
{
    /// <summary>One recipe button in the recipe picker.</summary>
    [DisallowMultipleComponent]
    public sealed class RecipeOptionView : MonoBehaviour
    {
        [SerializeField] private Button _button;
        [SerializeField] private TMP_Text _nameText;

        public event Action Clicked;

        public void Show(string displayName, bool selectable)
        {
            _nameText.text = displayName;
            _button.interactable = selectable;
        }

        private void OnEnable() => _button.onClick.AddListener(HandleClicked);

        private void OnDisable() => _button.onClick.RemoveListener(HandleClicked);

        private void HandleClicked() => Clicked?.Invoke();
    }
}
