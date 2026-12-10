using ChaiWala.Gameplay.Equipment;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Stats;

namespace ChaiWala.Tests.EditMode
{
    /// <summary>Builds an equipment line tier by tier; gates and effects go on the last tier added.</summary>
    public sealed class EquipmentBuilder
    {
        private readonly EquipmentDefinition _definition;
        private int _tierCount;

        public EquipmentBuilder(ContentTestUtility content, string id)
        {
            _definition = content.Create<EquipmentDefinition>(id);
            SerializedTestUtility.Set(_definition, "_displayName", p => p.stringValue = id);
            SerializedTestUtility.Set(_definition, "_tiers", p => p.arraySize = 0);
        }

        private string LastTier => $"_tiers.Array.data[{_tierCount - 1}]";

        public EquipmentBuilder Tier(string name, StageDefinition stage, long unlockCost, long baseCost, float growth, int maxLevel)
        {
            _tierCount++;
            SerializedTestUtility.Set(_definition, "_tiers", p => p.arraySize = _tierCount);
            var tier = LastTier;
            SerializedTestUtility.Set(_definition, tier + "._displayName", p => p.stringValue = name);
            SerializedTestUtility.Set(_definition, tier + "._requiredStage", p => p.objectReferenceValue = stage);
            SerializedTestUtility.Set(_definition, tier + "._unlockCost", p => p.longValue = unlockCost);
            SerializedTestUtility.Set(_definition, tier + "._progression._levels._baseCost", p => p.longValue = baseCost);
            SerializedTestUtility.Set(_definition, tier + "._progression._levels._growth", p => p.floatValue = growth);
            SerializedTestUtility.Set(_definition, tier + "._progression._levels._maxLevel", p => p.intValue = maxLevel);
            SerializedTestUtility.Set(_definition, tier + "._progression._levelGates", p => p.arraySize = 0);
            SerializedTestUtility.Set(_definition, tier + "._progression._baseEffects", p => p.arraySize = 0);
            SerializedTestUtility.Set(_definition, tier + "._progression._perLevelEffects", p => p.arraySize = 0);
            return this;
        }

        public EquipmentBuilder Gate(int level, StageDefinition stage)
        {
            var path = Append(LastTier + "._progression._levelGates");
            SerializedTestUtility.Set(_definition, path + "._level", p => p.intValue = level);
            SerializedTestUtility.Set(_definition, path + "._requiredStage", p => p.objectReferenceValue = stage);
            return this;
        }

        public EquipmentBuilder BaseEffect(StatType stat, StatOperation operation, float value) =>
            Effect("_baseEffects", stat, operation, value);

        public EquipmentBuilder PerLevel(StatType stat, StatOperation operation, float value) =>
            Effect("_perLevelEffects", stat, operation, value);

        public EquipmentDefinition Build() => _definition;

        private EquipmentBuilder Effect(string list, StatType stat, StatOperation operation, float value)
        {
            var path = Append($"{LastTier}._progression.{list}");
            SerializedTestUtility.Set(_definition, path + "._stat", p => p.enumValueIndex = (int)stat);
            SerializedTestUtility.Set(_definition, path + "._operation", p => p.enumValueIndex = (int)operation);
            SerializedTestUtility.Set(_definition, path + "._value", p => p.floatValue = value);
            return this;
        }

        /// <returns>Path of a new element added to the end of the list.</returns>
        private string Append(string listPath)
        {
            var index = 0;
            SerializedTestUtility.Set(_definition, listPath, p =>
            {
                index = p.arraySize;
                p.arraySize = index + 1;
            });
            return $"{listPath}.Array.data[{index}]";
        }
    }
}
