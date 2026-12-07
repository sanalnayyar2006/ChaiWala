using System.Collections;
using ChaiWala.App;
using ChaiWala.Core.SceneManagement;
using ChaiWala.UI.MainMenu;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace ChaiWala.Tests.PlayMode
{
    public sealed class MainMenuTests : BootstrapPlayModeTest
    {
        private const string GameSceneAssetPath = "Assets/_Project/ScriptableObjects/Scenes/Scene_Game.asset";

        [UnityTest]
        public IEnumerator PlayButton_LoadsGameScene()
        {
            var menuScene = PlayModeTestUtility.LoadSingleAsset<AppConfig>().StartupScene.SceneName;
            var gameScene = LoadGameScene().SceneName;

            yield return PlayModeTestUtility.LoadBootstrap();
            yield return PlayModeTestUtility.WaitForActiveScene(menuScene);
            yield return null;

            var view = Object.FindAnyObjectByType<MainMenuView>();
            Assert.IsNotNull(view, "Main menu view missing.");
            var button = view.GetComponentInChildren<Button>();
            button.onClick.Invoke();

            Assert.IsFalse(button.interactable, "Play should be disabled while loading.");
            yield return PlayModeTestUtility.WaitForActiveScene(gameScene);
        }

        private static SceneDefinition LoadGameScene()
        {
#if UNITY_EDITOR
            var scene = UnityEditor.AssetDatabase.LoadAssetAtPath<SceneDefinition>(GameSceneAssetPath);
            Assert.IsNotNull(scene, $"Missing {GameSceneAssetPath}.");
            return scene;
#else
            Assert.Ignore("Requires the editor asset database.");
            return null;
#endif
        }
    }
}
