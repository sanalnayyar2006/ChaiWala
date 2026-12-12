using System;
using ChaiWala.Core.Clock;
using ChaiWala.Core.SceneManagement;
using ChaiWala.UI.Settings;
using UnityEngine;

namespace ChaiWala.UI.Pause
{
    /// <summary>
    /// Pauses the game from the HUD: the clock stops and <see cref="IsPaused"/> tells the game loop to stand still.
    /// The menu offers resume, settings, and returning to the main menu (after <see cref="LeavingToMenu"/>).
    /// </summary>
    public sealed class PausePresenter : IDisposable
    {
        private readonly PauseMenuView _view;
        private readonly SettingsPresenter _settings;
        private readonly IGameClock _clock;
        private readonly ISceneLoader _sceneLoader;
        private readonly SceneDefinition _mainMenuScene;
        private bool _clockWasPaused;

        public PausePresenter(
            PauseMenuView view,
            SettingsPresenter settings,
            IGameClock clock,
            ISceneLoader sceneLoader,
            SceneDefinition mainMenuScene)
        {
            _view = view != null ? view : throw new ArgumentNullException(nameof(view));
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _sceneLoader = sceneLoader ?? throw new ArgumentNullException(nameof(sceneLoader));
            _mainMenuScene = mainMenuScene != null ? mainMenuScene : throw new ArgumentNullException(nameof(mainMenuScene));

            _view.ResumeClicked += Resume;
            _view.SettingsClicked += _settings.Open;
            _view.MainMenuClicked += GoToMainMenu;
            _view.Hide();
        }

        public bool IsPaused { get; private set; }

        /// <summary>Raised just before the main menu loads, so progress can be saved.</summary>
        public event Action LeavingToMenu;

        public void Pause()
        {
            if (IsPaused)
            {
                return;
            }

            IsPaused = true;
            _clockWasPaused = _clock.IsPaused;
            _clock.Pause();
            _view.Show();
        }

        public void Resume()
        {
            if (!IsPaused)
            {
                return;
            }

            IsPaused = false;
            _view.Hide();
            if (!_clockWasPaused)
            {
                _clock.Resume();
            }
        }

        public void Dispose()
        {
            if (_view == null)
            {
                return;
            }

            _view.ResumeClicked -= Resume;
            _view.SettingsClicked -= _settings.Open;
            _view.MainMenuClicked -= GoToMainMenu;
        }

        private async void GoToMainMenu()
        {
            if (_sceneLoader.IsLoading)
            {
                return;
            }

            try
            {
                LeavingToMenu?.Invoke();
                await _sceneLoader.LoadAsync(_mainMenuScene);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }
    }
}
