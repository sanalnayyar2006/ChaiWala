using System.Linq;
using ChaiWala.App;
using ChaiWala.Editor.Content;
using ChaiWala.Gameplay;
using ChaiWala.Gameplay.Content;
using NUnit.Framework;
using UnityEditor;

namespace ChaiWala.Tests.EditMode
{
    /// <summary>Guards the real content shipped with the game, not test fixtures.</summary>
    public sealed class ShippedContentTests
    {
        private static AppConfig LoadAppConfig()
        {
            var guids = AssetDatabase.FindAssets($"t:{nameof(AppConfig)}");
            Assert.AreEqual(1, guids.Length, "Expected exactly one AppConfig asset.");
            return AssetDatabase.LoadAssetAtPath<AppConfig>(AssetDatabase.GUIDToAssetPath(guids[0]));
        }

        private static ContentCatalog LoadShippedCatalog()
        {
            var config = LoadAppConfig();
            Assert.IsNotNull(config.ContentCatalog, "AppConfig has no content catalog assigned.");
            return config.ContentCatalog;
        }

        [Test]
        public void ShippedRushConfig_IsAssignedAndValid()
        {
            var rush = LoadAppConfig().RushConfig;
            Assert.IsNotNull(rush, "AppConfig has no rush config assigned.");

            var errors = new System.Collections.Generic.List<string>();
            rush.CollectErrors(errors);
            Assert.IsEmpty(errors, string.Join("\n", errors));
        }

        [Test]
        public void ShippedReputationConfig_IsAssignedAndValid()
        {
            var reputation = LoadAppConfig().ReputationConfig;
            Assert.IsNotNull(reputation, "AppConfig has no reputation config assigned.");

            var errors = new System.Collections.Generic.List<string>();
            reputation.CollectErrors(errors);
            Assert.IsEmpty(errors, string.Join("\n", errors));
        }

        [Test]
        public void ShippedEconomyConfig_IsAssignedAndValid()
        {
            var economy = LoadAppConfig().EconomyConfig;
            Assert.IsNotNull(economy, "AppConfig has no economy config assigned.");

            var errors = new System.Collections.Generic.List<string>();
            economy.CollectErrors(errors);
            Assert.IsEmpty(errors, string.Join("\n", errors));
        }

        [Test]
        public void ShippedCatalog_IsValid()
        {
            var errors = ContentValidator.Validate(LoadShippedCatalog(), ContentRules.CreateDefault());

            Assert.IsEmpty(errors, string.Join("\n", errors));
        }

        [Test]
        public void ShippedCatalog_ContainsEveryContentAsset()
        {
            var catalog = LoadShippedCatalog();
            var missing = ContentCatalogBuilder.FindAllDefinitions()
                .Where(definition => !catalog.Definitions.Contains(definition))
                .Select(AssetDatabase.GetAssetPath)
                .ToList();

            Assert.IsEmpty(missing, "Run ChaiWala ▸ Content ▸ Rebuild Catalog. Missing:\n" + string.Join("\n", missing));
        }
    }
}
