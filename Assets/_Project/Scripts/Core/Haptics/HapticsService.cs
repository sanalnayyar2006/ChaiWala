using System;
using ChaiWala.Core.Settings;

namespace ChaiWala.Core.Haptics
{
    public sealed class HapticsService : IHapticsService
    {
        private readonly ISettingsService _settings;
        private readonly IHapticsDriver _driver;

        public HapticsService(ISettingsService settings, IHapticsDriver driver)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _driver = driver ?? throw new ArgumentNullException(nameof(driver));
        }

        public void Play(HapticStrength strength)
        {
            if (_settings.VibrationEnabled)
            {
                _driver.Play(strength);
            }
        }
    }
}
