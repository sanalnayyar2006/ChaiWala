using ChaiWala.Core.SceneManagement;
using ChaiWala.UI.MainMenu;
using ChaiWala.UI.Settings;
using UnityEngine;

namespace ChaiWala.App.Scenes
{
    [DisallowMultipleComponent]
    public sealed class MainMenuInstaller : MonoBehaviour, ISceneInstaller
    {
        [SerializeField] private MainMenuView _view;
        [SerializeField] private SceneDefinition _gameScene;
        [SerializeField] private SettingsScreenView _settingsScreen;

        private MainMenuPresenter _presenter;

        public void Install(AppServices services)
        {
            _presenter = new MainMenuPresenter(_view, services.SceneLoader, _gameScene, new SettingsPresenter(_settingsScreen, services.SettingsService));
        }

        private void OnDestroy()
        {
            _presenter?.Dispose();
        }
    }
}
