using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChaiWala.UI.Settings
{
    /// <summary>Music and sound effects sliders, a vibration switch and a close button.</summary>
    [DisallowMultipleComponent]
    public sealed class SettingsScreenView : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private Slider _musicSlider;
        [SerializeField] private Slider _sfxSlider;
        [SerializeField] private Button _vibrationButton;
        [SerializeField] private TMP_Text _vibrationText;
        [SerializeField] private Button _closeButton;
        [Tooltip("{0} = On or Off.")]
        [SerializeField] private string _vibrationFormat = "Vibration: {0}";
        [SerializeField] private string _onText = "On";
        [SerializeField] private string _offText = "Off";

        public event Action<float> MusicChanged;

        public event Action<float> SfxChanged;

        public event Action VibrationToggled;

        public event Action CloseClicked;

        public bool IsOpen => _panel.activeSelf;

        /// <summary>Shows the current values without raising the change events.</summary>
        public void SetValues(float music, float sfx, bool vibration)
        {
            _musicSlider.SetValueWithoutNotify(music);
            _sfxSlider.SetValueWithoutNotify(sfx);
            _vibrationText.text = string.Format(_vibrationFormat, vibration ? _onText : _offText);
        }

        public void Show() => _panel.SetActive(true);

        public void Hide() => _panel.SetActive(false);

        private void OnEnable()
        {
            _musicSlider.onValueChanged.AddListener(HandleMusicChanged);
            _sfxSlider.onValueChanged.AddListener(HandleSfxChanged);
            _vibrationButton.onClick.AddListener(HandleVibrationClicked);
            _closeButton.onClick.AddListener(HandleCloseClicked);
        }

        private void OnDisable()
        {
            _musicSlider.onValueChanged.RemoveListener(HandleMusicChanged);
            _sfxSlider.onValueChanged.RemoveListener(HandleSfxChanged);
            _vibrationButton.onClick.RemoveListener(HandleVibrationClicked);
            _closeButton.onClick.RemoveListener(HandleCloseClicked);
        }

        private void HandleMusicChanged(float value) => MusicChanged?.Invoke(value);

        private void HandleSfxChanged(float value) => SfxChanged?.Invoke(value);

        private void HandleVibrationClicked() => VibrationToggled?.Invoke();

        private void HandleCloseClicked() => CloseClicked?.Invoke();
    }
}
