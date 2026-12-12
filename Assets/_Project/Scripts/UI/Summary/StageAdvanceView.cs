using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaiWala.UI.Summary
{
    /// <summary>The current stall, what the next stage needs, and a button to move up that shows only when ready.</summary>
    [DisallowMultipleComponent]
    public sealed class StageAdvanceView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _stageText;
        [SerializeField] private TMP_Text _requirementText;
        [SerializeField] private Button _advanceButton;
        [SerializeField] private TMP_Text _advanceButtonText;
        [Tooltip("{0} = current stage name.")]
        [SerializeField] private string _stageFormat = "Your stall: {0}";
        [Tooltip("{0} = next stage name, {1} = stars needed, {2} = coins needed.")]
        [SerializeField] private string _requirementFormat = "Next: {0} needs {1:0.0} stars and {2:N0} coins";
        [Tooltip("{0} = next stage name, {1} = coins it costs.")]
        [SerializeField] private string _advanceFormat = "Move to {0} ({1:N0})";

        public event Action AdvanceClicked;

        public void ShowStage(string stageName)
        {
            _stageText.text = string.Format(_stageFormat, stageName);
        }

        public void ShowNext(string stageName, float requiredStars, long requiredCoins, bool canAdvance)
        {
            _requirementText.text = string.Format(_requirementFormat, stageName, requiredStars, requiredCoins);
            _requirementText.gameObject.SetActive(true);
            _advanceButtonText.text = string.Format(_advanceFormat, stageName, requiredCoins);
            _advanceButton.gameObject.SetActive(canAdvance);
        }

        public void ShowFinalStage()
        {
            _requirementText.gameObject.SetActive(false);
            _advanceButton.gameObject.SetActive(false);
        }

        private void OnEnable() => _advanceButton.onClick.AddListener(HandleAdvanceClicked);

        private void OnDisable() => _advanceButton.onClick.RemoveListener(HandleAdvanceClicked);

        private void HandleAdvanceClicked() => AdvanceClicked?.Invoke();
    }
}
