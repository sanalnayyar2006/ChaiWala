using ChaiWala.Core.SceneManagement;
using UnityEngine;

namespace ChaiWala.App
{
    [CreateAssetMenu(fileName = "AppConfig", menuName = "ChaiWala/App/App Config")]
    public sealed class AppConfig : ScriptableObject
    {
        [SerializeField] private SceneDefinition _startupScene;

        public SceneDefinition StartupScene => _startupScene;
    }
}
