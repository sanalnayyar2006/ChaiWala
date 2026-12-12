using System;
using ChaiWala.Core.Settings;

namespace ChaiWala.UI.Settings
{
    /// <summary>Applies slider and switch changes to the settings at once, and saves them when the screen closes.</summary>
    public sealed class SettingsPresenter : IDisposable
    {
        private readonly SettingsScreenView _view;
        private readonly ISettingsService _settings;

        public SettingsPresenter(SettingsScreenView view, ISettingsService settings)
        {
            _view = view != null ? view : throw new ArgumentNullException(nameof(view));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));

            _view.MusicChanged += _settings.SetMusicVolume;
            _view.SfxChanged += _settings.SetSfxVolume;
            _view.VibrationToggled += ToggleVibration;
            _view.CloseClicked += Close;
            _view.Hide();
        }

        public bool IsOpen => _view.IsOpen;

        /// <summary>Raised after the screen closes.</summary>
        public event Action Closed;

        public void Open()
        {
            Refresh();
            _view.Show();
        }

        public void Close()
        {
            if (!_view.IsOpen)
            {
                return;
            }

            _settings.Save();
            _view.Hide();
            Closed?.Invoke();
        }

        public void Dispose()
        {
            if (_view == null)
            {
                return;
            }

            _view.MusicChanged -= _settings.SetMusicVolume;
            _view.SfxChanged -= _settings.SetSfxVolume;
            _view.VibrationToggled -= ToggleVibration;
            _view.CloseClicked -= Close;
        }

        private void ToggleVibration()
        {
            _settings.SetVibrationEnabled(!_settings.VibrationEnabled);
            Refresh();
        }

        private void Refresh() => _view.SetValues(_settings.MusicVolume, _settings.SfxVolume, _settings.VibrationEnabled);
    }
}
