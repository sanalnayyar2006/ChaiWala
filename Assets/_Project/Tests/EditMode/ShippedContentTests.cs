using System.Linq;
using ChaiWala.App;
using ChaiWala.Editor.Content;
using ChaiWala.Gameplay.Content;
using NUnit.Framework;
using UnityEditor;

namespace ChaiWala.Tests.EditMode
{
    /// <summary>Guards the real content shipped with the game, not test fixtures.</summary>
    public sealed class ShippedContentTests
    {
        private static ContentCatalog LoadShippedCatalog()
        {
            var guids = AssetDatabase.FindAssets($"t:{nameof(AppConfig)}");
            Assert.AreEqual(1, guids.Length, "Expected exactly one AppConfig asset.");
            var config = AssetDatabase.LoadAssetAtPath<AppConfig>(AssetDatabase.GUIDToAssetPath(guids[0]));
            Assert.IsNotNull(config.ContentCatalog, "AppConfig has no content catalog assigned.");
            return config.ContentCatalog;
        }

        [Test]
        public void ShippedCatalog_IsValid()
        {
            var errors = ContentValidator.Validate(LoadShippedCatalog());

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
