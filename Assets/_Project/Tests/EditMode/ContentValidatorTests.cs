using ChaiWala.Gameplay.Content;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    public sealed class ContentValidatorTests
    {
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

            CollectionAssert.IsEmpty(ContentValidator.Validate(catalog));
        }

        [Test]
        public void NullCatalog_IsReported()
        {
            Assert.AreEqual(1, ContentValidator.Validate(null).Count);
        }

        [Test]
        public void EmptyEntry_IsReported()
        {
            var catalog = _content.CreateCatalog(_content.Create<TestContent>("masala_chai"), null);

            Assert.AreEqual(1, ContentValidator.Validate(catalog).Count);
        }

        [Test]
        public void InvalidId_IsReported()
        {
            var catalog = _content.CreateCatalog(_content.Create<TestContent>("Masala Chai"));

            Assert.AreEqual(1, ContentValidator.Validate(catalog).Count);
        }

        [Test]
        public void DefinitionErrors_ArePrefixedWithAssetName()
        {
            var catalog = _content.CreateCatalog(_content.Create<ChaiWala.Gameplay.Recipes.RecipeDefinition>("masala_chai"));

            var errors = ContentValidator.Validate(catalog);

            Assert.IsNotEmpty(errors);
            StringAssert.StartsWith("'masala_chai' (masala_chai): ", errors[0]);
        }

        [Test]
        public void DuplicateId_AcrossTypes_IsReported()
        {
            var catalog = _content.CreateCatalog(
                _content.Create<TestContent>("masala_chai"),
                _content.Create<OtherTestContent>("masala_chai"));

            Assert.AreEqual(1, ContentValidator.Validate(catalog).Count);
        }
    }
}
