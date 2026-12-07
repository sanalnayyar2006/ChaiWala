using ChaiWala.Core.SceneManagement;
using ChaiWala.UI.MainMenu;
using UnityEngine;

namespace ChaiWala.App.Scenes
{
    [DisallowMultipleComponent]
    public sealed class MainMenuInstaller : MonoBehaviour, ISceneInstaller
    {
        [SerializeField] private MainMenuView _view;
        [SerializeField] private SceneDefinition _gameScene;

        private MainMenuPresenter _presenter;

        public void Install(AppServices services)
        {
            _presenter = new MainMenuPresenter(_view, services.SceneLoader, _gameScene);
        }

        private void OnDestroy()
        {
            _presenter?.Dispose();
        }
    }
}
