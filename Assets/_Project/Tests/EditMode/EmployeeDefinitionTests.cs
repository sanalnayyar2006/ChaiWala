using System.Collections.Generic;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Staff;
using ChaiWala.Gameplay.Stats;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    public sealed class EmployeeDefinitionTests
    {
        private const string Progression = "_progression.";

        private ContentTestUtility _content;
        private StageDefinition _stage2;
        private StageDefinition _stage3;
        private EmployeeDefinition _chotu;

        [SetUp]
        public void SetUp()
        {
            _content = new ContentTestUtility();
            _stage2 = CreateStage("stage_2", 2);
            _stage3 = CreateStage("stage_3", 3);
            _chotu = _content.Create<EmployeeDefinition>("chotu");
            SerializedTestUtility.Set(_chotu, "_displayName", p => p.stringValue = "Chotu");
            SerializedTestUtility.Set(_chotu, "_role", p => p.enumValueIndex = (int)StaffRole.Helper);
            SerializedTestUtility.Set(_chotu, "_requiredStage", p => p.objectReferenceValue = _stage2);
            SerializedTestUtility.Set(_chotu, "_hireCost", p => p.longValue = 300);
            SerializedTestUtility.Set(_chotu, Progression + "_levels._baseCost", p => p.longValue = 100);
            SerializedTestUtility.Set(_chotu, Progression + "_levels._growth", p => p.floatValue = 1.5f);
            SerializedTestUtility.Set(_chotu, Progression + "_levels._maxLevel", p => p.intValue = 5);
            SerializedTestUtility.Set(_chotu, Progression + "_baseEffects", p => p.arraySize = 1);
            SerializedTestUtility.Set(_chotu, Progression + "_baseEffects.Array.data[0]._stat", p => p.enumValueIndex = (int)StatType.OrderSpeed);
            SerializedTestUtility.Set(_chotu, Progression + "_baseEffects.Array.data[0]._operation", p => p.enumValueIndex = (int)StatOperation.Multiply);
            SerializedTestUtility.Set(_chotu, Progression + "_baseEffects.Array.data[0]._value", p => p.floatValue = 1.2f);
            SetGate(4, _stage3);
        }

        [TearDown]
        public void TearDown() => _content.DestroyAll();

        private StageDefinition CreateStage(string id, int number)
        {
            var stage = _content.Create<StageDefinition>(id);
            SerializedTestUtility.Set(stage, "_number", p => p.intValue = number);
            return stage;
        }

        private void SetGate(int level, StageDefinition stage)
        {
            SerializedTestUtility.Set(_chotu, Progression + "_levelGates", p => p.arraySize = 1);
            SerializedTestUtility.Set(_chotu, Progression + "_levelGates.Array.data[0]._level", p => p.intValue = level);
            SerializedTestUtility.Set(_chotu, Progression + "_levelGates.Array.data[0]._requiredStage", p => p.objectReferenceValue = stage);
        }

        private List<string> Errors()
        {
            var errors = new List<string>();
            _chotu.CollectErrors(errors);
            return errors;
        }

        [Test]
        public void ValidEmployee_HasNoErrors_AndExposesValues()
        {
            CollectionAssert.IsEmpty(Errors(), string.Join("\n", Errors()));
            Assert.AreEqual("Chotu", _chotu.DisplayName);
            Assert.AreEqual(StaffRole.Helper, _chotu.Role);
            Assert.AreSame(_stage2, _chotu.RequiredStage);
            Assert.AreEqual(300, _chotu.HireCost);
            Assert.AreEqual(150, _chotu.Progression.Levels.CostToReach(3));
            Assert.AreEqual(StatType.OrderSpeed, _chotu.Progression.BaseEffects[0].Stat);
            Assert.AreSame(_stage3, _chotu.Progression.LevelGates[0].RequiredStage);
        }

        [Test]
        public void MissingStage_IsReported()
        {
            SerializedTestUtility.Set(_chotu, "_requiredStage", p => p.objectReferenceValue = null);
            Assert.AreEqual(1, Errors().Count);
        }

        [Test]
        public void NegativeHireCost_IsReported()
        {
            SerializedTestUtility.Set(_chotu, "_hireCost", p => p.longValue = -1);
            Assert.AreEqual(1, Errors().Count);
        }

        [Test]
        public void EmptyName_IsReported()
        {
            SerializedTestUtility.Set(_chotu, "_displayName", p => p.stringValue = "");
            Assert.AreEqual(1, Errors().Count);
        }

        [Test]
        public void GateNotLaterThanHireStage_IsReported()
        {
            SetGate(4, _stage2);
            Assert.AreEqual(1, Errors().Count);
        }

        [Test]
        public void InvalidLevelCurve_IsReported()
        {
            SerializedTestUtility.Set(_chotu, Progression + "_levels._growth", p => p.floatValue = 0.5f);
            Assert.AreEqual(1, Errors().Count);
        }
    }
}
