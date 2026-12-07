using System.Collections.Generic;
using ChaiWala.Gameplay.Customers;
using ChaiWala.Gameplay.Recipes;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    public sealed class CustomerDefinitionTests
    {
        private ContentTestUtility _content;
        private RecipeDefinition _recipe;
        private CustomerDefinition _customer;

        [SetUp]
        public void SetUp()
        {
            _content = new ContentTestUtility();
            _recipe = _content.Create<RecipeDefinition>("cutting_chai");
            _customer = _content.Create<CustomerDefinition>("office_wallah");
            var stage = _content.Create<ChaiWala.Gameplay.Progression.StageDefinition>("stage_1");
            SerializedTestUtility.Set(_customer, "_requiredStage", p => p.objectReferenceValue = stage);
            SerializedTestUtility.Set(_customer, "_displayName", p => p.stringValue = "Office Wallah");
            SerializedTestUtility.Set(_customer, "_patienceSeconds", p => p.floatValue = 10f);
            SerializedTestUtility.SetFlavour(_customer, "_preferredFlavour", 0.4f, 0.3f, 0.5f);
            SetOrders(_recipe);
            SerializedTestUtility.Set(_customer, "_tip", p => p.longValue = 2);
        }

        [TearDown]
        public void TearDown() => _content.DestroyAll();

        private void SetOrders(params RecipeDefinition[] recipes)
        {
            SerializedTestUtility.Set(_customer, "_orders", list =>
            {
                list.arraySize = recipes.Length;
                for (var index = 0; index < recipes.Length; index++)
                {
                    list.GetArrayElementAtIndex(index).objectReferenceValue = recipes[index];
                }
            });
        }

        private List<string> Errors()
        {
            var errors = new List<string>();
            _customer.CollectErrors(errors);
            return errors;
        }

        [Test]
        public void ValidCustomer_HasNoErrors_AndExposesValues()
        {
            CollectionAssert.IsEmpty(Errors());
            Assert.AreEqual("Office Wallah", _customer.DisplayName);
            Assert.AreEqual(10f, _customer.PatienceSeconds);
            Assert.AreEqual(0.3f, _customer.PreferredFlavour.Spice);
            CollectionAssert.AreEqual(new[] { _recipe }, _customer.Orders);
            Assert.AreEqual(2, _customer.Tip);
        }

        [Test]
        public void EmptyOrders_IsReported()
        {
            SetOrders();
            Assert.AreEqual(1, Errors().Count);
        }

        [Test]
        public void MissingOrderEntry_IsReported()
        {
            SetOrders(_recipe, null);
            Assert.AreEqual(1, Errors().Count);
        }

        [TestCase(0f)]
        [TestCase(float.NaN)]
        public void NonPositivePatience_IsReported(float seconds)
        {
            SerializedTestUtility.Set(_customer, "_patienceSeconds", p => p.floatValue = seconds);
            Assert.AreEqual(1, Errors().Count);
        }

        [Test]
        public void NegativeTip_IsReported()
        {
            SerializedTestUtility.Set(_customer, "_tip", p => p.longValue = -1);
            Assert.AreEqual(1, Errors().Count);
        }

        [Test]
        public void PreferredFlavourOutOfRange_IsReported()
        {
            SerializedTestUtility.SetFlavour(_customer, "_preferredFlavour", -0.1f, 0.3f, 0.5f);
            Assert.AreEqual(1, Errors().Count);
        }

        [Test]
        public void MissingStage_IsReported()
        {
            SerializedTestUtility.Set(_customer, "_requiredStage", p => p.objectReferenceValue = null);
            Assert.AreEqual(1, Errors().Count);
        }

        [Test]
        public void EmptyName_IsReported()
        {
            SerializedTestUtility.Set(_customer, "_displayName", p => p.stringValue = "");
            Assert.AreEqual(1, Errors().Count);
        }
    }
}
