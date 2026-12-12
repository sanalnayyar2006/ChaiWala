using System.Collections;
using System.IO;
using ChaiWala.App;
using ChaiWala.Core.Interaction;
using ChaiWala.UI.Brewing;
using ChaiWala.UI.Hud;
using ChaiWala.UI.Rush;
using ChaiWala.UI.Summary;
using ChaiWala.UI.Upgrades;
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

        private const string BackupSuffix = ".bak";
        private const string SetAsideSuffix = ".testbackup";

        private string[] _savePaths;

        /// <summary>
        /// Moves any real progress save and its backup aside so the test starts a new game (the game
        /// loads the backup when the main file is missing), and puts them back after.
        /// </summary>
        [SetUp]
        public void SetAsideProgress()
        {
            var progressPath = Path.Combine(Application.persistentDataPath, ProgressSaveFile);
            _savePaths = new[] { progressPath, progressPath + BackupSuffix };
            foreach (var path in _savePaths)
            {
                if (File.Exists(path))
                {
                    File.Move(path, path + SetAsideSuffix);
                }
            }
        }

        [TearDown]
        public void RestoreProgress()
        {
            foreach (var path in _savePaths)
            {
                // Remove anything the test saved (an upgrade purchase saves straight away).
                if (File.Exists(path))
                {
                    File.Delete(path);
                }

                if (File.Exists(path + SetAsideSuffix))
                {
                    File.Move(path + SetAsideSuffix, path);
                }
            }
        }

        [UnityTest]
        public IEnumerator EnteringGame_StartsDayOneRush()
        {
            var menuScene = PlayModeTestUtility.LoadSingleAsset<AppConfig>().StartupScene.SceneName;

            yield return PlayModeTestUtility.LoadBootstrap();
            yield return PlayModeTestUtility.WaitForActiveScene(menuScene);
            yield return null;
            GameObject.Find("PlayButton").GetComponent<Button>().onClick.Invoke();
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
            Assert.AreEqual("3.0 stars", hud.transform.Find("Reputation").GetComponent<TMP_Text>().text, "New game starts at 3 stars.");
        }

        [UnityTest]
        public IEnumerator UpgradeScreen_OpensFromHud_AndBuysStoveLevel()
        {
            yield return EnterGame();

            var hud = Object.FindAnyObjectByType<HudView>();
            GameObject.Find("UpgradesButton").GetComponent<Button>().onClick.Invoke();
            var screen = Object.FindAnyObjectByType<UpgradeScreenView>();
            Assert.IsTrue(screen.IsOpen, "HUD button opens the upgrade screen during the rush.");

            var rows = Object.FindObjectsByType<UpgradeRowView>(FindObjectsSortMode.None);
            Assert.AreEqual(3, rows.Length, "One row per equipment line (stove, kettle) and one for Chotu.");

            var coins = hud.transform.Find("Coins").GetComponent<TMP_Text>().text;
            var stoveRow = System.Array.Find(rows, row => row.transform.Find("Name").GetComponent<TMP_Text>().text == "Gas Stove");
            Assert.IsNotNull(stoveRow, "Stove row missing.");
            stoveRow.transform.Find("BuyButton").GetComponent<Button>().onClick.Invoke();

            Assert.AreEqual("Level 2/6", stoveRow.transform.Find("Level").GetComponent<TMP_Text>().text);
            Assert.AreNotEqual(coins, hud.transform.Find("Coins").GetComponent<TMP_Text>().text, "Coins were spent.");
            Assert.IsTrue(File.Exists(_savePaths[0]), "A purchase saves progress.");
        }

        [UnityTest]
        public IEnumerator StoveTap_WithoutOrder_OpensRecipePicker_AndStartsAKettleFill()
        {
            yield return EnterGame();

            var picker = Object.FindAnyObjectByType<RecipePickerView>();
            Assert.IsFalse(picker.IsOpen, "Picker starts hidden.");
            var kettleLabel = GameObject.Find("Kettle").transform.Find("ContentsLabel").GetComponentInChildren<TMP_Text>();
            Assert.AreEqual("Empty 0/1", kettleLabel.text);

            Object.FindAnyObjectByType<StoveView>().OnTapped(default(TapContext));
            Assert.IsTrue(picker.IsOpen, "Stove tap with no order asks for a recipe.");

            var options = Object.FindObjectsByType<RecipeOptionView>(FindObjectsSortMode.None);
            Assert.AreEqual(2, options.Length, "Stage 1 offers its two recipes (cutting, adrak).");
            options[0].GetComponent<Button>().onClick.Invoke();
            Assert.IsFalse(picker.IsOpen);

            var stoveLabel = GameObject.Find("Stove").transform.Find("RecipeLabel").GetComponentInChildren<TMP_Text>();
            var waited = 0f;
            while (stoveLabel.text.Length == 0 && waited < 5f)
            {
                waited += Time.deltaTime;
                yield return null;
            }

            Assert.IsNotEmpty(stoveLabel.text, "The chai wala walked to the stove and started brewing.");
        }

        [UnityTest]
        public IEnumerator PauseMenu_StopsTheRush_AndOpensSettings()
        {
            yield return EnterGame();

            var pause = GameObject.Find("PauseMenu").transform.Find("Panel").gameObject;
            var settings = GameObject.Find("SettingsScreen").transform.Find("Panel").gameObject;
            Assert.IsFalse(pause.activeSelf);

            GameObject.Find("PauseButton").GetComponent<Button>().onClick.Invoke();
            Assert.IsTrue(pause.activeSelf, "The pause button opens the pause menu.");
            var hud = Object.FindAnyObjectByType<HudView>();
            var clock = hud.transform.Find("Clock").GetComponent<TMP_Text>();
            var frozen = clock.text;
            for (var frame = 0; frame < 5; frame++)
            {
                yield return null;
            }

            Assert.AreEqual(frozen, clock.text, "The clock stands still while paused.");

            GameObject.Find("SettingsButton").GetComponent<Button>().onClick.Invoke();
            Assert.IsTrue(settings.activeSelf, "Settings opens from the pause menu.");
            GameObject.Find("CloseButton").GetComponent<Button>().onClick.Invoke();
            Assert.IsFalse(settings.activeSelf);

            GameObject.Find("ResumeButton").GetComponent<Button>().onClick.Invoke();
            Assert.IsFalse(pause.activeSelf, "Resume closes the pause menu.");
        }

        private static IEnumerator EnterGame()
        {
            var menuScene = PlayModeTestUtility.LoadSingleAsset<AppConfig>().StartupScene.SceneName;
            yield return PlayModeTestUtility.LoadBootstrap();
            yield return PlayModeTestUtility.WaitForActiveScene(menuScene);
            yield return null;
            GameObject.Find("PlayButton").GetComponent<Button>().onClick.Invoke();
            yield return PlayModeTestUtility.WaitForActiveScene(GameSceneName);
            yield return null;
            yield return null;
        }
    }
}
