using System.Collections.Generic;
using ChaiWala.Gameplay.Content;
using ChaiWala.Gameplay.Progression;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    public sealed class StageTests
    {
        private ContentTestUtility _content;

        [SetUp]
        public void SetUp() => _content = new ContentTestUtility();

        [TearDown]
        public void TearDown() => _content.DestroyAll();

        private StageDefinition CreateStage(string id, int number)
        {
            var stage = _content.Create<StageDefinition>(id);
            SerializedTestUtility.Set(stage, "_displayName", p => p.stringValue = id);
            SerializedTestUtility.Set(stage, "_number", p => p.intValue = number);
            return stage;
        }

        private static List<string> Errors(ContentDefinition definition)
        {
            var errors = new List<string>();
            definition.CollectErrors(errors);
            return errors;
        }

        private static List<string> RuleErrors(params ContentDefinition[] definitions)
        {
            var errors = new List<string>();
            new StageNumberingRule().Check(definitions, errors);
            return errors;
        }

        [Test]
        public void ValidStage_HasNoErrors_AndExposesValues()
        {
            var stage = CreateStage("corner_stall", 2);
            SerializedTestUtility.Set(stage, "_requiredReputation", p => p.floatValue = 3.5f);
            SerializedTestUtility.Set(stage, "_requiredCoins", p => p.longValue = 5000);

            CollectionAssert.IsEmpty(Errors(stage));
            Assert.AreEqual(2, stage.Number);
            Assert.AreEqual(3.5f, stage.RequiredReputation);
            Assert.AreEqual(5000, stage.RequiredCoins);
        }

        [Test]
        public void InvalidFields_AreReported()
        {
            var stage = CreateStage("bad", 0);
            SerializedTestUtility.Set(stage, "_displayName", p => p.stringValue = "");
            SerializedTestUtility.Set(stage, "_requiredReputation", p => p.floatValue = 6f);
            SerializedTestUtility.Set(stage, "_requiredCoins", p => p.longValue = -1);

            Assert.AreEqual(4, Errors(stage).Count);
        }

        [Test]
        public void Numbering_ContiguousFromOne_IsValid()
        {
            CollectionAssert.IsEmpty(RuleErrors(CreateStage("b", 2), null, CreateStage("a", 1), _content.Create<TestContent>("other")));
        }

        [Test]
        public void Numbering_NoStages_IsValid()
        {
            CollectionAssert.IsEmpty(RuleErrors());
        }

        [Test]
        public void Numbering_Duplicate_IsReported()
        {
            Assert.AreEqual(1, RuleErrors(CreateStage("a", 1), CreateStage("b", 1)).Count);
        }

        [Test]
        public void Numbering_Gap_IsReported()
        {
            Assert.AreEqual(1, RuleErrors(CreateStage("a", 1), CreateStage("c", 3)).Count);
        }

        [Test]
        public void Numbering_NotStartingAtOne_IsReported()
        {
            Assert.AreEqual(1, RuleErrors(CreateStage("b", 2)).Count);
        }
    }
}
