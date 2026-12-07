using System.Collections;
using ChaiWala.App;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChaiWala.Tests.PlayMode
{
    internal static class PlayModeTestUtility
    {
        private const int BootstrapBuildIndex = 0;
        private const float TimeoutSeconds = 10f;

        /// <summary>Loads the Bootstrap scene and waits until it is active, so stale scenes cannot satisfy later waits.</summary>
        public static IEnumerator LoadBootstrap()
        {
            SceneManager.LoadScene(BootstrapBuildIndex, LoadSceneMode.Single);
            var deadline = Time.realtimeSinceStartup + TimeoutSeconds;
            while (SceneManager.GetActiveScene().buildIndex != BootstrapBuildIndex && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }
        }

        public static IEnumerator WaitForActiveScene(string sceneName)
        {
            var deadline = Time.realtimeSinceStartup + TimeoutSeconds;
            while (SceneManager.GetActiveScene().name != sceneName && Time.realtimeSinceStartup < deadline)
            {
                yield return null;
            }

            Assert.AreEqual(sceneName, SceneManager.GetActiveScene().name);
        }

        public static void DestroyBootstrappers()
        {
            foreach (var bootstrapper in Object.FindObjectsByType<Bootstrapper>(FindObjectsInactive.Include))
            {
                Object.Destroy(bootstrapper.gameObject);
            }
        }

        public static T LoadSingleAsset<T>() where T : Object
        {
#if UNITY_EDITOR
            var guids = UnityEditor.AssetDatabase.FindAssets($"t:{typeof(T).Name}");
            Assert.AreEqual(1, guids.Length, $"Expected exactly one {typeof(T).Name} asset.");
            return UnityEditor.AssetDatabase.LoadAssetAtPath<T>(UnityEditor.AssetDatabase.GUIDToAssetPath(guids[0]));
#else
            Assert.Ignore("Requires the editor asset database.");
            return null;
#endif
        }
    }
}
