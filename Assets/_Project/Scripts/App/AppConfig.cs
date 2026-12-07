using ChaiWala.Core.SceneManagement;
using ChaiWala.Core.Settings;
using UnityEngine;

namespace ChaiWala.App
{
    [CreateAssetMenu(fileName = "AppConfig", menuName = "ChaiWala/App/App Config")]
    public sealed class AppConfig : ScriptableObject
    {
        [SerializeField] private SceneDefinition _startupScene;
        [SerializeField] private SettingsConfig _settingsConfig;

        public SceneDefinition StartupScene => _startupScene;

        public SettingsConfig SettingsConfig => _settingsConfig;
    }
}
