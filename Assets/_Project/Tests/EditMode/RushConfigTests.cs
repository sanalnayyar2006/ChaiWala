using System.Collections.Generic;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    public sealed class RushConfigTests
    {
        private RushTestContent _content;

        [SetUp]
        public void SetUp() => _content = new RushTestContent();

        [TearDown]
        public void TearDown() => _content.DestroyAll();

        private List<string> Errors(ChaiWala.Gameplay.Rush.RushConfig config)
        {
            var errors = new List<string>();
            config.CollectErrors(errors);
            return errors;
        }

        [Test]
        public void Defaults_AreValid()
        {
            CollectionAssert.IsEmpty(Errors(_content.Config()));
        }

        [Test]
        public void InvalidValues_AreReported()
        {
            Assert.AreEqual(4, Errors(_content.Config(customers: 0, minGap: 5f, maxGap: 2f, capacity: 0, walkSpeed: 0f)).Count);
        }
    }
}
