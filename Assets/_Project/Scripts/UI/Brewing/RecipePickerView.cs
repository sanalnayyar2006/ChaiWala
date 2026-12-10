using System;
using UnityEngine;
using UnityEngine.UI;

namespace ChaiWala.UI.Brewing
{
    /// <summary>
    /// Popup listing recipes to brew for the kettle. Options are copies of an inactive template,
    /// stacked downward from the template's position.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class RecipePickerView : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private Button _cancelButton;
        [SerializeField] private RecipeOptionView _optionTemplate;
        [Tooltip("Vertical distance between options, in canvas units.")]
        [SerializeField, Min(0f)] private float _optionSpacing = 170f;

        private int _optionCount;

        public event Action CancelClicked;

        public bool IsOpen => _panel.activeSelf;

        public RecipeOptionView CreateOption()
        {
            var option = Instantiate(_optionTemplate, _optionTemplate.transform.parent);
            var rect = (RectTransform)option.transform;
            rect.anchoredPosition = ((RectTransform)_optionTemplate.transform).anchoredPosition + Vector2.down * (_optionSpacing * _optionCount);
            option.name = $"{_optionTemplate.name} {_optionCount + 1}";
            option.gameObject.SetActive(true);
            _optionCount++;
            return option;
        }

        public void Show() => _panel.SetActive(true);

        public void Hide() => _panel.SetActive(false);

        private void Awake() => _optionTemplate.gameObject.SetActive(false);

        private void OnEnable() => _cancelButton.onClick.AddListener(HandleCancelClicked);

        private void OnDisable() => _cancelButton.onClick.RemoveListener(HandleCancelClicked);

        private void HandleCancelClicked() => CancelClicked?.Invoke();
    }
}
