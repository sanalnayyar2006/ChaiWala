using System;
using ChaiWala.Core.SceneManagement;
using UnityEngine;

namespace ChaiWala.UI.MainMenu
{
    public sealed class MainMenuPresenter : IDisposable
    {
        private readonly MainMenuView _view;
        private readonly ISceneLoader _sceneLoader;
        private readonly SceneDefinition _gameScene;

        public MainMenuPresenter(MainMenuView view, ISceneLoader sceneLoader, SceneDefinition gameScene)
        {
            _view = view != null ? view : throw new ArgumentNullException(nameof(view));
            _sceneLoader = sceneLoader ?? throw new ArgumentNullException(nameof(sceneLoader));
            _gameScene = gameScene != null ? gameScene : throw new ArgumentNullException(nameof(gameScene));

            _view.PlayClicked += OnPlayClicked;
        }

        public void Dispose()
        {
            _view.PlayClicked -= OnPlayClicked;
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
