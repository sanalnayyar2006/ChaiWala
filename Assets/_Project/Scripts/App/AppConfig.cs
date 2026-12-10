using ChaiWala.Core.Clock;
using ChaiWala.Core.Interaction;
using ChaiWala.Core.SceneManagement;
using ChaiWala.Core.Settings;
using ChaiWala.Gameplay.Content;
using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Reputation;
using ChaiWala.Gameplay.Rush;
using UnityEngine;

namespace ChaiWala.App
{
    [CreateAssetMenu(fileName = "AppConfig", menuName = "ChaiWala/App/App Config")]
    public sealed class AppConfig : ScriptableObject
    {
        [SerializeField] private SceneDefinition _startupScene;
        [SerializeField] private SettingsConfig _settingsConfig;
        [SerializeField] private TimeConfig _timeConfig;
        [SerializeField] private TapConfig _tapConfig;
        [SerializeField] private ContentCatalog _contentCatalog;
        [SerializeField] private EconomyConfig _economyConfig;
        [SerializeField] private RushConfig _rushConfig;
        [SerializeField] private ReputationConfig _reputationConfig;

        public SceneDefinition StartupScene => _startupScene;

        public SettingsConfig SettingsConfig => _settingsConfig;

        public TimeConfig TimeConfig => _timeConfig;

        public TapConfig TapConfig => _tapConfig;

        public ContentCatalog ContentCatalog => _contentCatalog;

        public EconomyConfig EconomyConfig => _economyConfig;

        public RushConfig RushConfig => _rushConfig;

        public ReputationConfig ReputationConfig => _reputationConfig;
    }
}
