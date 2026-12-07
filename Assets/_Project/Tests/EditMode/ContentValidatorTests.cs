using ChaiWala.Gameplay.Content;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    public sealed class ContentValidatorTests
    {
        private static readonly IContentRule[] NoRules = System.Array.Empty<IContentRule>();
        private ContentTestUtility _content;

        [SetUp]
        public void SetUp() => _content = new ContentTestUtility();

        [TearDown]
        public void TearDown() => _content.DestroyAll();

        [Test]
        public void ValidCatalog_HasNoErrors()
        {
            var catalog = _content.CreateCatalog(
                _content.Create<TestContent>("masala_chai"),
                _content.Create<OtherTestContent>("samosa"));

            CollectionAssert.IsEmpty(ContentValidator.Validate(catalog, NoRules));
        }

        [Test]
        public void NullCatalog_IsReported()
        {
            Assert.AreEqual(1, ContentValidator.Validate(null, NoRules).Count);
        }

        [Test]
        public void EmptyEntry_IsReported()
        {
            var catalog = _content.CreateCatalog(_content.Create<TestContent>("masala_chai"), null);

            Assert.AreEqual(1, ContentValidator.Validate(catalog, NoRules).Count);
        }

        [Test]
        public void InvalidId_IsReported()
        {
            var catalog = _content.CreateCatalog(_content.Create<TestContent>("Masala Chai"));

            Assert.AreEqual(1, ContentValidator.Validate(catalog, NoRules).Count);
        }

        [Test]
        public void DefinitionErrors_ArePrefixedWithAssetName()
        {
            var catalog = _content.CreateCatalog(_content.Create<ChaiWala.Gameplay.Recipes.RecipeDefinition>("masala_chai"));

            var errors = ContentValidator.Validate(catalog, NoRules);

            Assert.IsNotEmpty(errors);
            StringAssert.StartsWith("'masala_chai' (masala_chai): ", errors[0]);
        }

        [Test]
        public void Rules_ReceiveAllEntries_AndAddErrors()
        {
            var chai = _content.Create<TestContent>("masala_chai");
            var rule = new RecordingRule();

            var errors = ContentValidator.Validate(_content.CreateCatalog(chai, null), new IContentRule[] { rule });

            CollectionAssert.AreEqual(new ContentDefinition[] { chai, null }, rule.Received);
            CollectionAssert.Contains(errors, RecordingRule.Error);
        }

        private sealed class RecordingRule : IContentRule
        {
            public const string Error = "rule error";

            public System.Collections.Generic.List<ContentDefinition> Received { get; } = new();

            public void Check(System.Collections.Generic.IReadOnlyList<ContentDefinition> definitions, System.Collections.Generic.ICollection<string> errors)
            {
                Received.AddRange(definitions);
                errors.Add(Error);
            }
        }

        [Test]
        public void DuplicateId_AcrossTypes_IsReported()
        {
            var catalog = _content.CreateCatalog(
                _content.Create<TestContent>("masala_chai"),
                _content.Create<OtherTestContent>("masala_chai"));

            Assert.AreEqual(1, ContentValidator.Validate(catalog, NoRules).Count);
        }
    }
}
