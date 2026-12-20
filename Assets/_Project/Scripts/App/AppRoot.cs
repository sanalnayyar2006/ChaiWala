using System;
using System.IO;
using ChaiWala.App.Scenes;
using ChaiWala.Core.Audio;
using ChaiWala.Core.Clock;
using ChaiWala.Core.Events;
using ChaiWala.Core.Haptics;
using ChaiWala.Core.Haptics.Platforms;
using ChaiWala.Core.Interaction;
using ChaiWala.Core.Lifecycle;
using ChaiWala.Core.Save;
using ChaiWala.Core.SceneManagement;
using ChaiWala.Core.Settings;
using ChaiWala.Gameplay;
using ChaiWala.Gameplay.Content;
using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Equipment;
using ChaiWala.Gameplay.Idle;
using ChaiWala.Gameplay.Progress;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Reputation;
using ChaiWala.Gameplay.Staff;
using ChaiWala.Gameplay.Tutorial;
using ChaiWala.Gameplay.Stats;
using ChaiWala.Gameplay.Upgrades;
using UnityEngine;

namespace ChaiWala.App
{
    /// <summary>
    /// Composition root: creates long-lived services, wires their dependencies and starts the app.
    /// </summary>
    public sealed class AppRoot : IDisposable
    {
        private const string SaveFolderName = "saves";

        private readonly AppConfig _config;
        private readonly AppServices _services;
        private readonly SceneInstallerRunner _sceneInstallerRunner;
        private readonly AudioService _audioService;
        private readonly GameClock _gameClock;
        private readonly TapInputService _tapInput;
        private readonly IdleIncomeService _idleIncome;
        private readonly AppLifecycle _lifecycle = new();

        /// <param name="persistentRoot">Transform that survives scene loads; owns runtime objects such as audio sources.</param>
        public AppRoot(AppConfig config, Transform persistentRoot)
        {
            _config = config != null ? config : throw new ArgumentNullException(nameof(config));
            if (persistentRoot == null)
            {
                throw new ArgumentNullException(nameof(persistentRoot));
            }

            var content = new ContentDatabase(_config.ContentCatalog, ContentRules.CreateDefault());
            var saveService = new SaveService(
                new FileSaveStorage(Path.Combine(Application.persistentDataPath, SaveFolderName)),
                new JsonSaveSerializer());
            var settingsService = new SettingsService(saveService, _config.SettingsConfig);
            _audioService = new AudioService(settingsService, persistentRoot);
            var hapticsService = new HapticsService(settingsService, HapticsDriverFactory.CreateForCurrentPlatform());
            _gameClock = new GameClock(_config.TimeConfig);
            var progressStore = new ProgressStore(saveService, content, _config.EconomyConfig);
            var savedProgress = progressStore.Load();
            var wallet = new CoinWallet(savedProgress.Coins);
            var equipment = new EquipmentInventory(content);
            var reputation = new ReputationService(_config.ReputationConfig);
            var stages = new StageProgression(content, wallet, reputation);
            var tutorial = new TutorialProgress();
            var staff = new StaffRoster(content, wallet, () => stages.Current);
            var progress = new ProgressService(progressStore, savedProgress, wallet, _gameClock, equipment, reputation, stages, staff, () => DateTime.UtcNow, tutorial);
            _idleIncome = new IdleIncomeService(
                _config.EconomyConfig,
                wallet,
                reputation,
                staff,
                _config.ReputationConfig.StartingStars,
                () => DateTime.UtcNow,
                savedProgress.SavedAtUtcTicks > 0 ? new DateTime(savedProgress.SavedAtUtcTicks, DateTimeKind.Utc) : null);
            _idleIncome.Collect();
            var upgrades = new UpgradeService(equipment, wallet, () => stages.Current);
            _tapInput = new TapInputService(_config.TapConfig);

            _services = new AppServices(
                new SceneLoader(),
                new EventBus(),
                saveService,
                settingsService,
                _audioService,
                hapticsService,
                _gameClock,
                _tapInput,
                content,
                wallet,
                _config.RushConfig,
                progress,
                _lifecycle,
                equipment,
                upgrades,
                new CompositeStats(new EquipmentStats(equipment), new StaffStats(staff)),
                reputation,
                _config.ReputationConfig,
                stages,
                staff,
                _idleIncome,
                tutorial,
                new AffordableUpgrades(equipment, upgrades, staff, wallet, stages));
            _sceneInstallerRunner = new SceneInstallerRunner(_services);
        }

        public Awaitable StartAsync()
        {
            return _services.SceneLoader.LoadAsync(_config.StartupScene);
        }

        /// <summary>Advances per-frame services. Called once per frame by the bootstrapper.</summary>
        public void Tick(float deltaSeconds)
        {
            _tapInput.Tick(deltaSeconds);
            _gameClock.Tick(deltaSeconds);
        }

        /// <summary>
        /// Called when the app is backgrounded or quitting. Mobile OSes may kill a backgrounded app
        /// without further notice, so pending data is persisted here.
        /// </summary>
        public void HandleAppSuspending()
        {
            _lifecycle.NotifySuspending();
            _idleIncome.MarkAway();
            try
            {
                _services.SettingsService.Save();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }

        /// <summary>Called when the app returns from the background: pays idle income for the time away.</summary>
        public void HandleAppResumed()
        {
            _idleIncome.Collect();
        }

        public void Dispose()
        {
            _sceneInstallerRunner.Dispose();
            _audioService.Dispose();
        }
    }
}
