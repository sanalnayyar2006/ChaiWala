using System;
using UnityEngine;
using UnityEngine.UI;

namespace ChaiWala.UI.Upgrades
{
    /// <summary>
    /// Full-screen panel listing equipment rows. Rows are copies of an inactive template, stacked
    /// downward from the template's position.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class UpgradeScreenView : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private Button _closeButton;
        [SerializeField] private UpgradeRowView _rowTemplate;
        [Tooltip("Vertical distance between rows, in canvas units.")]
        [SerializeField, Min(0f)] private float _rowSpacing = 220f;

        private int _rowCount;

        public event Action CloseClicked;

        public bool IsOpen => _panel.activeSelf;

        public UpgradeRowView CreateRow()
        {
            var row = Instantiate(_rowTemplate, _rowTemplate.transform.parent);
            var rect = (RectTransform)row.transform;
            rect.anchoredPosition = ((RectTransform)_rowTemplate.transform).anchoredPosition + Vector2.down * (_rowSpacing * _rowCount);
            row.name = $"{_rowTemplate.name} {_rowCount + 1}";
            row.gameObject.SetActive(true);
            _rowCount++;
            return row;
        }

        public void Show() => _panel.SetActive(true);

        public void Hide() => _panel.SetActive(false);

        private void Awake() => _rowTemplate.gameObject.SetActive(false);

        private void OnEnable() => _closeButton.onClick.AddListener(HandleCloseClicked);

        private void OnDisable() => _closeButton.onClick.RemoveListener(HandleCloseClicked);

        private void HandleCloseClicked() => CloseClicked?.Invoke();
    }
}
