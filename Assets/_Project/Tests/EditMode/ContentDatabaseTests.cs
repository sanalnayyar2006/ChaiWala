using System;
using ChaiWala.Gameplay.Content;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    public sealed class ContentDatabaseTests
    {
        private static readonly IContentRule[] NoRules = Array.Empty<IContentRule>();
        private ContentTestUtility _content;

        [SetUp]
        public void SetUp() => _content = new ContentTestUtility();

        [TearDown]
        public void TearDown() => _content.DestroyAll();

        [Test]
        public void NullCatalog_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new ContentDatabase(null, NoRules));
        }

        [Test]
        public void InvalidCatalog_ThrowsWithAllErrors()
        {
            var catalog = _content.CreateCatalog(
                _content.Create<TestContent>("dup"),
                _content.Create<TestContent>("dup"),
                _content.Create<TestContent>("Bad Id"));

            var exception = Assert.Throws<ContentValidationException>(() => new ContentDatabase(catalog, NoRules));
            Assert.AreEqual(2, exception.Errors.Count);
        }

        [Test]
        public void TryGet_KnownIdAndType_ReturnsDefinition()
        {
            var chai = _content.Create<TestContent>("masala_chai");
            var database = new ContentDatabase(_content.CreateCatalog(chai), NoRules);

            Assert.IsTrue(database.TryGet<TestContent>("masala_chai", out var found));
            Assert.AreSame(chai, found);
        }

        [Test]
        public void TryGet_BaseType_ReturnsDefinition()
        {
            var chai = _content.Create<TestContent>("masala_chai");
            var database = new ContentDatabase(_content.CreateCatalog(chai), NoRules);

            Assert.IsTrue(database.TryGet<ContentDefinition>("masala_chai", out var found));
            Assert.AreSame(chai, found);
        }

        [Test]
        public void TryGet_WrongType_ReturnsFalse()
        {
            var database = new ContentDatabase(_content.CreateCatalog(_content.Create<TestContent>("masala_chai")), NoRules);

            Assert.IsFalse(database.TryGet<OtherTestContent>("masala_chai", out var found));
            Assert.IsNull(found);
        }

        [TestCase("unknown")]
        [TestCase(null)]
        public void TryGet_UnknownId_ReturnsFalse(string id)
        {
            var database = new ContentDatabase(_content.CreateCatalog(_content.Create<TestContent>("masala_chai")), NoRules);

            Assert.IsFalse(database.TryGet<TestContent>(id, out _));
        }

        [Test]
        public void GetAll_ReturnsOnlyThatType_InCatalogOrder()
        {
            var first = _content.Create<TestContent>("b_first");
            var other = _content.Create<OtherTestContent>("samosa");
            var second = _content.Create<TestContent>("a_second");
            var database = new ContentDatabase(_content.CreateCatalog(first, other, second), NoRules);

            CollectionAssert.AreEqual(new[] { first, second }, database.GetAll<TestContent>());
            CollectionAssert.AreEqual(new[] { other }, database.GetAll<OtherTestContent>());
            Assert.AreSame(database.GetAll<TestContent>(), database.GetAll<TestContent>());
        }
    }
}
