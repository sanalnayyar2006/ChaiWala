using ChaiWala.Gameplay.Content;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    public sealed class ContentIdRulesTests
    {
        [TestCase("masala_chai")]
        [TestCase("stove_2")]
        [TestCase("a")]
        public void ValidIds_AreAccepted(string id)
        {
            Assert.IsTrue(ContentIdRules.IsValid(id));
        }

        [TestCase(null)]
        [TestCase("")]
        [TestCase("Masala")]
        [TestCase("masala chai")]
        [TestCase("masala-chai")]
        [TestCase("chai.masala")]
        public void InvalidIds_AreRejected(string id)
        {
            Assert.IsFalse(ContentIdRules.IsValid(id));
        }

        [Test]
        public void IdLongerThanMax_IsRejected()
        {
            Assert.IsTrue(ContentIdRules.IsValid(new string('a', ContentIdRules.MaxLength)));
            Assert.IsFalse(ContentIdRules.IsValid(new string('a', ContentIdRules.MaxLength + 1)));
        }
    }
}
