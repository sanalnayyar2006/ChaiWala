using System;
using ChaiWala.Core.Audio;
using ChaiWala.Core.Clock;
using ChaiWala.Core.Events;
using ChaiWala.Core.Haptics;
using ChaiWala.Core.Interaction;
using ChaiWala.Core.Lifecycle;
using ChaiWala.Core.Save;
using ChaiWala.Core.SceneManagement;
using ChaiWala.Core.Settings;
using ChaiWala.Gameplay.Content;
using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Equipment;
using ChaiWala.Gameplay.Idle;
using ChaiWala.Gameplay.Progress;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Reputation;
using ChaiWala.Gameplay.Rush;
using ChaiWala.Gameplay.Staff;
using ChaiWala.Gameplay.Tutorial;
using ChaiWala.Gameplay.Stats;
using ChaiWala.Gameplay.Upgrades;

namespace ChaiWala.App
{
    /// <summary>Long-lived services created by <see cref="AppRoot"/> and handed to scene installers.</summary>
    public sealed class AppServices
    {
        public AppServices(
            ISceneLoader sceneLoader,
            IEventBus eventBus,
            ISaveService saveService,
            ISettingsService settingsService,
            IAudioService audioService,
            IHapticsService hapticsService,
            IGameClock gameClock,
            ITapInputService tapInput,
            IContentDatabase content,
            ICoinWallet wallet,
            RushConfig rushConfig,
            IProgressService progress,
            IAppLifecycle lifecycle,
            IEquipmentInventory equipment,
            IUpgradeService upgrades,
            IStatProvider stats,
            IReputationService reputation,
            ICustomerRating customerRating,
            IStageProgression stages,
            IStaffRoster staff,
            IIdleIncome idleIncome,
            ITutorialProgress tutorial,
            IAffordableUpgrades affordableUpgrades)
        {
            AffordableUpgrades = affordableUpgrades ?? throw new ArgumentNullException(nameof(affordableUpgrades));
            Reputation = reputation ?? throw new ArgumentNullException(nameof(reputation));
            CustomerRating = customerRating ?? throw new ArgumentNullException(nameof(customerRating));
            Stages = stages ?? throw new ArgumentNullException(nameof(stages));
            Tutorial = tutorial ?? throw new ArgumentNullException(nameof(tutorial));
            IdleIncome = idleIncome ?? throw new ArgumentNullException(nameof(idleIncome));
            Staff = staff ?? throw new ArgumentNullException(nameof(staff));
            Equipment = equipment ?? throw new ArgumentNullException(nameof(equipment));
            Upgrades = upgrades ?? throw new ArgumentNullException(nameof(upgrades));
            Stats = stats ?? throw new ArgumentNullException(nameof(stats));
            Progress = progress ?? throw new ArgumentNullException(nameof(progress));
            Lifecycle = lifecycle ?? throw new ArgumentNullException(nameof(lifecycle));
            RushConfig = rushConfig != null ? rushConfig : throw new ArgumentNullException(nameof(rushConfig));
            Wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            Content = content ?? throw new ArgumentNullException(nameof(content));
            TapInput = tapInput ?? throw new ArgumentNullException(nameof(tapInput));
            GameClock = gameClock ?? throw new ArgumentNullException(nameof(gameClock));
            HapticsService = hapticsService ?? throw new ArgumentNullException(nameof(hapticsService));
            AudioService = audioService ?? throw new ArgumentNullException(nameof(audioService));
            SceneLoader = sceneLoader ?? throw new ArgumentNullException(nameof(sceneLoader));
            EventBus = eventBus ?? throw new ArgumentNullException(nameof(eventBus));
            SaveService = saveService ?? throw new ArgumentNullException(nameof(saveService));
            SettingsService = settingsService ?? throw new ArgumentNullException(nameof(settingsService));
        }

        public ISceneLoader SceneLoader { get; }

        public IEventBus EventBus { get; }

        public ISaveService SaveService { get; }

        public ISettingsService SettingsService { get; }

        public IAudioService AudioService { get; }

        public IHapticsService HapticsService { get; }

        public IGameClock GameClock { get; }

        public ITapInputService TapInput { get; }

        public IContentDatabase Content { get; }

        public ICoinWallet Wallet { get; }

        public RushConfig RushConfig { get; }

        public IProgressService Progress { get; }

        public IAppLifecycle Lifecycle { get; }

        public IEquipmentInventory Equipment { get; }

        public IAffordableUpgrades AffordableUpgrades { get; }

        public IUpgradeService Upgrades { get; }

        /// <summary>Effects of owned equipment and hired staff, applied to the rush.</summary>
        public IStatProvider Stats { get; }

        public IReputationService Reputation { get; }

        /// <summary>Stars each customer gives the day.</summary>
        public ICustomerRating CustomerRating { get; }

        /// <summary>The stall's current stage and the check for moving up.</summary>
        public IStageProgression Stages { get; }

        /// <summary>Employees the player can hire and train.</summary>
        public IStaffRoster Staff { get; }

        /// <summary>Coins earned while the app was closed.</summary>
        public IIdleIncome IdleIncome { get; }

        /// <summary>What the tutorial has already taught.</summary>
        public ITutorialProgress Tutorial { get; }
    }
}
