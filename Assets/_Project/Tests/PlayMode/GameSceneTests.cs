using System.Collections;
using System.IO;
using ChaiWala.App;
using ChaiWala.UI.Hud;
using ChaiWala.UI.Rush;
using ChaiWala.UI.Summary;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace ChaiWala.Tests.PlayMode
{
    public sealed class GameSceneTests : BootstrapPlayModeTest
    {
        private const string GameSceneName = "Game";
        private const string VisualsChildName = "Visuals";
        private const string SummaryPanelChildName = "Panel";
        private const string ProgressSaveFile = "saves/progress.json";

        private string _progressPath;
        private string _backupPath;

        /// <summary>Moves any real progress save aside so the test starts a new game, and puts it back after.</summary>
        [SetUp]
        public void SetAsideProgress()
        {
            _progressPath = Path.Combine(Application.persistentDataPath, ProgressSaveFile);
            _backupPath = _progressPath + ".testbackup";
            if (File.Exists(_progressPath))
            {
                File.Move(_progressPath, _backupPath);
            }
        }

        [TearDown]
        public void RestoreProgress()
        {
            if (File.Exists(_backupPath))
            {
                File.Copy(_backupPath, _progressPath, overwrite: true);
                File.Delete(_backupPath);
            }
        }

        [UnityTest]
        public IEnumerator EnteringGame_StartsDayOneRush()
        {
            var menuScene = PlayModeTestUtility.LoadSingleAsset<AppConfig>().StartupScene.SceneName;

            yield return PlayModeTestUtility.LoadBootstrap();
            yield return PlayModeTestUtility.WaitForActiveScene(menuScene);
            yield return null;
            Object.FindAnyObjectByType<Button>().onClick.Invoke();
            yield return PlayModeTestUtility.WaitForActiveScene(GameSceneName);
            yield return null;
            yield return null;

            var slots = Object.FindObjectsByType<CustomerSlotView>(FindObjectsSortMode.None);
            Assert.AreEqual(3, slots.Length, "Expected three queue slots.");
            var frontSlot = GameObject.Find("CustomerSlot1").GetComponent<CustomerSlotView>();
            Assert.IsTrue(frontSlot.transform.Find(VisualsChildName).gameObject.activeSelf, "The first customer arrives immediately.");

            var summary = Object.FindAnyObjectByType<DaySummaryView>();
            Assert.IsFalse(summary.transform.Find(SummaryPanelChildName).gameObject.activeSelf, "Summary is hidden during the rush.");

            var hud = Object.FindAnyObjectByType<HudView>();
            var day = hud.transform.Find("Day").GetComponent<TMP_Text>();
            Assert.AreEqual("Day 1", day.text);
        }
    }
}
