using ChaiWala.Core.Randomness;
using ChaiWala.Core.SceneManagement;
using ChaiWala.Gameplay.Customers;
using ChaiWala.Gameplay.Rush;
using ChaiWala.Gameplay.Tutorial;
using ChaiWala.UI.Brewing;
using ChaiWala.UI.Common;
using ChaiWala.UI.Game;
using ChaiWala.UI.Hud;
using ChaiWala.UI.Rush;
using ChaiWala.UI.Summary;
using ChaiWala.UI.Idle;
using ChaiWala.UI.Pause;
using ChaiWala.UI.Settings;
using ChaiWala.UI.Tutorial;
using ChaiWala.UI.Upgrades;
using UnityEngine;

namespace ChaiWala.App.Scenes
{
    /// <summary>Builds the Game scene's day loop from app services and drives it every frame.</summary>
    [DisallowMultipleComponent]
    public sealed class GameInstaller : MonoBehaviour, ISceneInstaller
    {
        [SerializeField] private RushView _rushView;
        [SerializeField] private HudView _hudView;
        [SerializeField] private DaySummaryView _summaryView;
        [SerializeField] private UpgradeScreenView _upgradeScreen;
        [SerializeField] private RecipePickerView _recipePicker;
        [SerializeField] private ConfirmDialogView _emptyKettleConfirm;
        [SerializeField] private StageAdvanceView _stageAdvance;
        [SerializeField] private ConfirmDialogView _advanceStageConfirm;

        [SerializeField] private IdleEarningsView _idleEarnings;
        [SerializeField] private PauseMenuView _pauseMenu;
        [SerializeField] private SettingsScreenView _settingsScreen;
        [SerializeField] private SceneDefinition _mainMenuScene;
        [SerializeField] private TutorialView _tutorialView;
        [SerializeField] private TutorialConfig _tutorialConfig;
        [SerializeField] private ServeFeedbackView _serveFeedback;

        private GamePresenter _presenter;
        private IdleEarningsPresenter _idlePresenter;

        public void Install(AppServices services)
        {
            var customers = services.Content.GetAll<CustomerDefinition>();
            var random = new SystemRandomSource();
            var layout = _rushView.CreateLayout();

            var hud = new HudPresenter(_hudView, services.Wallet, services.GameClock, services.Reputation, services.AffordableUpgrades);
            var upgrades = new UpgradePresenter(_upgradeScreen, services.Equipment, services.Upgrades, services.Staff, services.Wallet);
            var brewRules = new BrewRules(services.Stats, services.RushConfig);
            _presenter = new GamePresenter(
                _rushView,
                hud,
                _summaryView,
                upgrades,
                new KettlePresenter(_recipePicker, _emptyKettleConfirm),
                new TutorialPresenter(
                    _tutorialView,
                    services.Tutorial,
                    _tutorialConfig,
                    _rushView,
                    services.GameClock,
                    services.Stages,
                    services.Staff),
                new StagePresenter(_stageAdvance, _advanceStageConfirm, services.Stages, services.Wallet, services.Reputation),
                new PausePresenter(
                    _pauseMenu,
                    new SettingsPresenter(_settingsScreen, services.SettingsService),
                    services.GameClock,
                    services.SceneLoader,
                    _mainMenuScene),
                new ServeFeedbackPresenter(_serveFeedback, _rushView, hud, services.HapticsService),
                () => new RushSession(
                    services.RushConfig,
                    services.GameClock,
                    services.Wallet,
                    random,
                    customers,
                    services.Stages.Current.Number,
                    layout,
                    brewRules,
                    services.CustomerRating),
                services.Progress,
                services.Content,
                services.Lifecycle,
                services.Reputation);
            _idlePresenter = new IdleEarningsPresenter(_idleEarnings, services.IdleIncome);
            _presenter.Begin();
        }

        private void Update()
        {
            _presenter?.Tick(Time.deltaTime);
        }

        private void OnDestroy()
        {
            _idlePresenter?.Dispose();
            _idlePresenter = null;
            _presenter?.Dispose();
            _presenter = null;
        }
    }
}
