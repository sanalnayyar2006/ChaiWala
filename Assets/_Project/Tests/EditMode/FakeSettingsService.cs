using System;
using ChaiWala.Core.Settings;

namespace ChaiWala.Tests.EditMode
{
    /// <summary>In-memory settings for tests; every setter raises <see cref="Changed"/>.</summary>
    internal sealed class FakeSettingsService : ISettingsService
    {
        public float MusicVolume { get; private set; } = 1f;

        public float SfxVolume { get; private set; } = 1f;

        public bool VibrationEnabled { get; private set; } = true;

        public event Action Changed;

        public int SubscriberCount => Changed?.GetInvocationList().Length ?? 0;

        public void SetMusicVolume(float volume)
        {
            MusicVolume = volume;
            Changed?.Invoke();
        }

        public void SetSfxVolume(float volume)
        {
            SfxVolume = volume;
            Changed?.Invoke();
        }

        public void SetVibrationEnabled(bool enabled)
        {
            VibrationEnabled = enabled;
            Changed?.Invoke();
        }

        public void Save()
        {
        }
    }
}
