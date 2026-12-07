using UnityEngine;

namespace ChaiWala.Core.Settings
{
    /// <summary>Default player settings, used on first launch or when no settings are saved.</summary>
    [CreateAssetMenu(fileName = "SettingsConfig", menuName = "ChaiWala/Core/Settings Config")]
    public sealed class SettingsConfig : ScriptableObject
    {
        [SerializeField, Range(0f, 1f)] private float _defaultMusicVolume = 1f;
        [SerializeField, Range(0f, 1f)] private float _defaultSfxVolume = 1f;
        [SerializeField] private bool _defaultVibrationEnabled = true;

        public SettingsData CreateDefaults()
        {
            return new SettingsData
            {
                MusicVolume = _defaultMusicVolume,
                SfxVolume = _defaultSfxVolume,
                VibrationEnabled = _defaultVibrationEnabled,
            };
        }
    }
}
