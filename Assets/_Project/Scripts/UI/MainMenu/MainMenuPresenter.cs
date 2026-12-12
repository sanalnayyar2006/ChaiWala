using System;
using ChaiWala.Core.SceneManagement;
using ChaiWala.UI.Settings;
using UnityEngine;

namespace ChaiWala.UI.MainMenu
{
    public sealed class MainMenuPresenter : IDisposable
    {
        private readonly MainMenuView _view;
        private readonly ISceneLoader _sceneLoader;
        private readonly SceneDefinition _gameScene;
        private readonly SettingsPresenter _settings;

        public MainMenuPresenter(MainMenuView view, ISceneLoader sceneLoader, SceneDefinition gameScene, SettingsPresenter settings)
        {
            _view = view != null ? view : throw new ArgumentNullException(nameof(view));
            _sceneLoader = sceneLoader ?? throw new ArgumentNullException(nameof(sceneLoader));
            _gameScene = gameScene != null ? gameScene : throw new ArgumentNullException(nameof(gameScene));

            _settings = settings ?? throw new ArgumentNullException(nameof(settings));

            _view.PlayClicked += OnPlayClicked;
            _view.SettingsClicked += _settings.Open;
        }

        public void Dispose()
        {
            _view.PlayClicked -= OnPlayClicked;
            _view.SettingsClicked -= _settings.Open;
            _settings.Dispose();
        }

        private async void OnPlayClicked()
        {
            if (_sceneLoader.IsLoading)
            {
                return;
            }

            _view.SetInteractable(false);
            try
            {
                await _sceneLoader.LoadAsync(_gameScene);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                if (_view != null)
                {
                    _view.SetInteractable(true);
                }
            }
        }
    }
}
