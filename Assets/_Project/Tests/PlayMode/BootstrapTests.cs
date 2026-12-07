using System.Collections;
using ChaiWala.App;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace ChaiWala.Tests.PlayMode
{
    public sealed class BootstrapTests
    {
        private const int BootstrapBuildIndex = 0;
        private const float TimeoutSeconds = 10f;

        [TearDown]
        public void TearDown()
        {
            foreach (var bootstrapper in Object.FindObjectsByType<Bootstrapper>(FindObjectsInactive.Include))
            {
                Object.Destroy(bootstrapper.gameObject);
            }
        }

        [UnityTest]
        public IEnumerator Bootstrap_LoadsStartupScene()
        {
            var expectedScene = LoadAppConfig().StartupScene.SceneName;

            SceneManager.LoadScene(BootstrapBuildIndex, LoadSceneMode.Single);

            var deadline = Time.realtimeSinceStartup + TimeoutSeconds;
            while (SceneManager.GetActiveScene().name != expectedScene && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.AreEqual(expectedScene, SceneManager.GetActiveScene().name);
            Assert.IsNotNull(Object.FindAnyObjectByType<Bootstrapper>(), "Bootstrapper should survive the scene change.");
        }

        private static AppConfig LoadAppConfig()
        {
#if UNITY_EDITOR
            var guids = UnityEditor.AssetDatabase.FindAssets($"t:{nameof(AppConfig)}");
            Assert.AreEqual(1, guids.Length, "Expected exactly one AppConfig asset.");
            var path = UnityEditor.AssetDatabase.GUIDToAssetPath(guids[0]);
            return UnityEditor.AssetDatabase.LoadAssetAtPath<AppConfig>(path);
#else
            Assert.Ignore("Requires the editor asset database.");
            return null;
#endif
        }
    }
}
