using System;

namespace ChaiWala.Core.Settings
{
    public interface ISettingsService
    {
        float MusicVolume { get; }

        float SfxVolume { get; }

        bool VibrationEnabled { get; }

        /// <summary>Raised after any setting actually changes value.</summary>
        event Action Changed;

        /// <param name="volume">Clamped to 0..1.</param>
        void SetMusicVolume(float volume);

        /// <param name="volume">Clamped to 0..1.</param>
        void SetSfxVolume(float volume);

        void SetVibrationEnabled(bool enabled);

        /// <summary>Persists settings if anything changed since the last save.</summary>
        void Save();
    }
}
