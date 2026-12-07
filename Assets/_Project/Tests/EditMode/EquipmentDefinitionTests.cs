using System.Collections.Generic;
using ChaiWala.Gameplay.Equipment;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Stats;
using NUnit.Framework;
using UnityEditor;

namespace ChaiWala.Tests.EditMode
{
    public sealed class EquipmentDefinitionTests
    {
        private ContentTestUtility _content;
        private StageDefinition _stage1;
        private StageDefinition _stage2;
        private EquipmentDefinition _kettle;

        [SetUp]
        public void SetUp()
        {
            _content = new ContentTestUtility();
            _stage1 = CreateStage("stage_1", 1);
            _stage2 = CreateStage("stage_2", 2);
            _kettle = _content.Create<EquipmentDefinition>("kettle");
            SerializedTestUtility.Set(_kettle, "_displayName", p => p.stringValue = "Kettle");
            SerializedTestUtility.Set(_kettle, "_tiers", p => p.arraySize = 2);
            SetTier(0, "Kettle", _stage1, 0);
            SetTier(1, "Deg", _stage2, 500);
            SetGate(0, 0, 6, _stage2);
            SetEffect(0, "_baseEffects", StatType.BrewSpeed, StatOperation.Multiply, 1f);
            SetEffect(0, "_perLevelEffects", StatType.BrewSpeed, StatOperation.Multiply, 1.05f);
        }

        [TearDown]
        public void TearDown() => _content.DestroyAll();

        private StageDefinition CreateStage(string id, int number)
        {
            var stage = _content.Create<StageDefinition>(id);
            SerializedTestUtility.Set(stage, "_number", p => p.intValue = number);
            return stage;
        }

        private static string Tier(int index) => $"_tiers.Array.data[{index}]";

        private void SetTier(int index, string name, StageDefinition stage, long unlockCost)
        {
            var tier = Tier(index);
            SerializedTestUtility.Set(_kettle, tier + "._displayName", p => p.stringValue = name);
            SerializedTestUtility.Set(_kettle, tier + "._requiredStage", p => p.objectReferenceValue = stage);
            SerializedTestUtility.Set(_kettle, tier + "._unlockCost", p => p.longValue = unlockCost);
            SerializedTestUtility.Set(_kettle, tier + "._progression._levels._baseCost", p => p.longValue = 50);
            SerializedTestUtility.Set(_kettle, tier + "._progression._levels._growth", p => p.floatValue = 1.2f);
            SerializedTestUtility.Set(_kettle, tier + "._progression._levels._maxLevel", p => p.intValue = 10);
            SerializedTestUtility.Set(_kettle, tier + "._progression._levelGates", p => p.arraySize = 0);
            SerializedTestUtility.Set(_kettle, tier + "._progression._baseEffects", p => p.arraySize = 0);
            SerializedTestUtility.Set(_kettle, tier + "._progression._perLevelEffects", p => p.arraySize = 0);
        }

        private void SetGate(int tierIndex, int gateIndex, int level, StageDefinition stage)
        {
            var gates = Tier(tierIndex) + "._progression._levelGates";
            SerializedTestUtility.Set(_kettle, gates, p => p.arraySize = System.Math.Max(p.arraySize, gateIndex + 1));
            var gate = $"{gates}.Array.data[{gateIndex}]";
            SerializedTestUtility.Set(_kettle, gate + "._level", p => p.intValue = level);
            SerializedTestUtility.Set(_kettle, gate + "._requiredStage", p => p.objectReferenceValue = stage);
        }

        private void SetEffect(int tierIndex, string list, StatType stat, StatOperation operation, float value)
        {
            var path = $"{Tier(tierIndex)}._progression.{list}";
            SerializedTestUtility.Set(_kettle, path, p => p.arraySize = 1);
            SerializedTestUtility.Set(_kettle, path + ".Array.data[0]._stat", p => p.enumValueIndex = (int)stat);
            SerializedTestUtility.Set(_kettle, path + ".Array.data[0]._operation", p => p.enumValueIndex = (int)operation);
            SerializedTestUtility.Set(_kettle, path + ".Array.data[0]._value", p => p.floatValue = value);
        }

        private List<string> Errors()
        {
            var errors = new List<string>();
            _kettle.CollectErrors(errors);
            return errors;
        }

        [Test]
        public void ValidLine_HasNoErrors_AndExposesTiers()
        {
            CollectionAssert.IsEmpty(Errors(), string.Join("\n", Errors()));
            Assert.AreEqual(2, _kettle.Tiers.Count);
            var first = _kettle.Tiers[0];
            Assert.AreEqual("Kettle", first.DisplayName);
            Assert.AreSame(_stage1, first.RequiredStage);
            Assert.AreEqual(60, first.Progression.Levels.CostToReach(3));
            Assert.AreSame(_stage2, first.Progression.LevelGates[0].RequiredStage);
            Assert.AreEqual(StatType.BrewSpeed, first.Progression.PerLevelEffects[0].Stat);
            Assert.AreEqual(500, _kettle.Tiers[1].UnlockCost);
        }

        [Test]
        public void NoTiers_IsReported()
        {
            SerializedTestUtility.Set(_kettle, "_tiers", p => p.arraySize = 0);
            Assert.AreEqual(1, Errors().Count);
        }

        [Test]
        public void TierWithoutStage_IsReported()
        {
            SerializedTestUtility.Set(_kettle, Tier(1) + "._requiredStage", p => p.objectReferenceValue = null);
            Assert.AreEqual(1, Errors().Count);
        }

        [Test]
        public void TierStagesGoingBackwards_IsReported()
        {
            SerializedTestUtility.Set(_kettle, Tier(0) + "._requiredStage", p => p.objectReferenceValue = _stage2);
            SerializedTestUtility.Set(_kettle, Tier(0) + "._progression._levelGates", p => p.arraySize = 0);
            SerializedTestUtility.Set(_kettle, Tier(1) + "._requiredStage", p => p.objectReferenceValue = _stage1);
            Assert.AreEqual(1, Errors().Count);
        }

        [Test]
        public void GateAboveMaxLevel_IsReported()
        {
            SetGate(0, 0, 11, _stage2);
            Assert.AreEqual(1, Errors().Count);
        }

        [Test]
        public void GateNotLaterThanTierStage_IsReported()
        {
            SetGate(0, 0, 6, _stage1);
            Assert.AreEqual(1, Errors().Count);
        }

        [Test]
        public void GatesOutOfOrder_AreReported()
        {
            var stage3 = CreateStage("stage_3", 3);
            SetGate(0, 0, 8, stage3);
            SetGate(0, 1, 6, _stage2);
            Assert.AreEqual(2, Errors().Count);
        }

        [Test]
        public void InvalidEffect_IsReported()
        {
            SetEffect(1, "_baseEffects", StatType.Seats, StatOperation.Multiply, 0f);
            Assert.AreEqual(1, Errors().Count);
        }

        [Test]
        public void NegativeUnlockCost_IsReported()
        {
            SerializedTestUtility.Set(_kettle, Tier(1) + "._unlockCost", p => p.longValue = -1);
            Assert.AreEqual(1, Errors().Count);
        }
    }
}
