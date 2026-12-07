using System;
using ChaiWala.Core.Save;
using UnityEngine;

namespace ChaiWala.Core.Settings
{
    /// <summary>
    /// Holds player settings in memory. Changes mark the settings dirty instead of writing immediately,
    /// so dragging a slider does not write to disk every frame; call <see cref="Save"/> to persist.
    /// </summary>
    public sealed class SettingsService : ISettingsService
    {
        private static readonly SaveKey SaveKey = new("settings");

        private readonly ISaveService _saveService;
        private readonly SettingsData _data;
        private bool _isDirty;

        public SettingsService(ISaveService saveService, SettingsConfig config)
        {
            _saveService = saveService ?? throw new ArgumentNullException(nameof(saveService));
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            var defaults = config.CreateDefaults();
            _data = _saveService.TryLoad<SettingsData>(SaveKey, out var saved) ? saved : defaults;
            _data.MusicVolume = SanitizeVolume(_data.MusicVolume, defaults.MusicVolume);
            _data.SfxVolume = SanitizeVolume(_data.SfxVolume, defaults.SfxVolume);
        }

        public event Action Changed;

        public float MusicVolume => _data.MusicVolume;

        public float SfxVolume => _data.SfxVolume;

        public bool VibrationEnabled => _data.VibrationEnabled;

        public void SetMusicVolume(float volume)
        {
            var sanitized = ValidateVolume(volume);
            if (Mathf.Approximately(_data.MusicVolume, sanitized))
            {
                return;
            }

            _data.MusicVolume = sanitized;
            MarkChanged();
        }

        public void SetSfxVolume(float volume)
        {
            var sanitized = ValidateVolume(volume);
            if (Mathf.Approximately(_data.SfxVolume, sanitized))
            {
                return;
            }

            _data.SfxVolume = sanitized;
            MarkChanged();
        }

        public void SetVibrationEnabled(bool enabled)
        {
            if (_data.VibrationEnabled == enabled)
            {
                return;
            }

            _data.VibrationEnabled = enabled;
            MarkChanged();
        }

        public void Save()
        {
            if (!_isDirty)
            {
                return;
            }

            _saveService.Save(SaveKey, _data);
            _isDirty = false;
        }

        private void MarkChanged()
        {
            _isDirty = true;
            Changed?.Invoke();
        }

        private static float ValidateVolume(float volume)
        {
            if (float.IsNaN(volume))
            {
                throw new ArgumentException("Volume cannot be NaN.", nameof(volume));
            }

            return Mathf.Clamp01(volume);
        }

        /// <summary>Repairs out-of-range or NaN values coming from a stored file.</summary>
        private static float SanitizeVolume(float volume, float fallback)
        {
            return float.IsNaN(volume) ? fallback : Mathf.Clamp01(volume);
        }
    }
}
