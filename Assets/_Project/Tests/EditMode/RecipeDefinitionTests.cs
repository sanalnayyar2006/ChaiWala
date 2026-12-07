using System.Collections.Generic;
using ChaiWala.Gameplay.Recipes;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    public sealed class RecipeDefinitionTests
    {
        private ContentTestUtility _content;
        private RecipeDefinition _recipe;

        [SetUp]
        public void SetUp()
        {
            _content = new ContentTestUtility();
            _recipe = _content.Create<RecipeDefinition>("masala_chai");
            var stage = _content.Create<ChaiWala.Gameplay.Progression.StageDefinition>("stage_1");
            SerializedTestUtility.Set(_recipe, "_requiredStage", p => p.objectReferenceValue = stage);
            SerializedTestUtility.Set(_recipe, "_displayName", p => p.stringValue = "Masala Chai");
            SerializedTestUtility.Set(_recipe, "_price", p => p.longValue = 20);
            SerializedTestUtility.Set(_recipe, "_brewSeconds", p => p.floatValue = 3f);
            SerializedTestUtility.SetFlavour(_recipe, "_flavour", 0.5f, 0.8f, 0.6f);
        }

        [TearDown]
        public void TearDown() => _content.DestroyAll();

        private List<string> Errors()
        {
            var errors = new List<string>();
            _recipe.CollectErrors(errors);
            return errors;
        }

        [Test]
        public void ValidRecipe_HasNoErrors_AndExposesValues()
        {
            CollectionAssert.IsEmpty(Errors());
            Assert.AreEqual("Masala Chai", _recipe.DisplayName);
            Assert.AreEqual(20, _recipe.Price);
            Assert.AreEqual(3f, _recipe.BrewSeconds);
            Assert.AreEqual(0.8f, _recipe.Flavour.Spice);
        }

        [Test]
        public void MissingStage_IsReported()
        {
            SerializedTestUtility.Set(_recipe, "_requiredStage", p => p.objectReferenceValue = null);
            Assert.AreEqual(1, Errors().Count);
        }

        [Test]
        public void EmptyName_IsReported()
        {
            SerializedTestUtility.Set(_recipe, "_displayName", p => p.stringValue = " ");
            Assert.AreEqual(1, Errors().Count);
        }

        [TestCase(0)]
        [TestCase(-5)]
        public void NonPositivePrice_IsReported(long price)
        {
            SerializedTestUtility.Set(_recipe, "_price", p => p.longValue = price);
            Assert.AreEqual(1, Errors().Count);
        }

        [TestCase(0f)]
        [TestCase(float.NaN)]
        public void NonPositiveBrewTime_IsReported(float seconds)
        {
            SerializedTestUtility.Set(_recipe, "_brewSeconds", p => p.floatValue = seconds);
            Assert.AreEqual(1, Errors().Count);
        }

        [Test]
        public void FlavourOutOfRange_IsReported()
        {
            SerializedTestUtility.SetFlavour(_recipe, "_flavour", 0.5f, 1.5f, 0.6f);
            Assert.AreEqual(1, Errors().Count);
        }
    }
}
