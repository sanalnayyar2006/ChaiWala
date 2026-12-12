using ChaiWala.Gameplay.Customers;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Recipes;
using ChaiWala.Gameplay.Reputation;
using ChaiWala.Gameplay.Rush;
using UnityEngine;

namespace ChaiWala.Tests.EditMode
{
    /// <summary>Builds rush content (stages, recipes, customers, config) for tests.</summary>
    public sealed class RushTestContent
    {
        private readonly ContentTestUtility _content = new();

        public StageDefinition Stage(int number, float requiredReputation = 0f, long requiredCoins = 0)
        {
            var stage = _content.Create<StageDefinition>($"stage_{number}");
            SerializedTestUtility.Set(stage, "_number", p => p.intValue = number);
            SerializedTestUtility.Set(stage, "_requiredReputation", p => p.floatValue = requiredReputation);
            SerializedTestUtility.Set(stage, "_requiredCoins", p => p.longValue = requiredCoins);
            return stage;
        }

        public RecipeDefinition Recipe(string id, StageDefinition stage, long price, float brewSeconds, RecipeKind kind = RecipeKind.Drink)
        {
            var recipe = _content.Create<RecipeDefinition>(id);
            SerializedTestUtility.Set(recipe, "_requiredStage", p => p.objectReferenceValue = stage);
            SerializedTestUtility.Set(recipe, "_kind", p => p.enumValueIndex = (int)kind);
            SerializedTestUtility.Set(recipe, "_price", p => p.longValue = price);
            SerializedTestUtility.Set(recipe, "_brewSeconds", p => p.floatValue = brewSeconds);
            return recipe;
        }

        public CustomerDefinition Customer(string id, StageDefinition stage, float patience, long tip, params RecipeDefinition[] orders)
        {
            var customer = _content.Create<CustomerDefinition>(id);
            SerializedTestUtility.Set(customer, "_requiredStage", p => p.objectReferenceValue = stage);
            SerializedTestUtility.Set(customer, "_patienceSeconds", p => p.floatValue = patience);
            SerializedTestUtility.Set(customer, "_tip", p => p.longValue = tip);
            SerializedTestUtility.Set(customer, "_orders", list =>
            {
                list.arraySize = orders.Length;
                for (var index = 0; index < orders.Length; index++)
                {
                    list.GetArrayElementAtIndex(index).objectReferenceValue = orders[index];
                }
            });
            return customer;
        }

        public RushConfig Config(int customers = 12, float minGap = 6f, float maxGap = 14f, int capacity = 3, float walkSpeed = 6f)
        {
            var config = ScriptableObject.CreateInstance<RushConfig>();
            SerializedTestUtility.Set(config, "_customersPerRush", p => p.intValue = customers);
            SerializedTestUtility.Set(config, "_minArrivalGapSeconds", p => p.floatValue = minGap);
            SerializedTestUtility.Set(config, "_maxArrivalGapSeconds", p => p.floatValue = maxGap);
            SerializedTestUtility.Set(config, "_queueCapacity", p => p.intValue = capacity);
            SerializedTestUtility.Set(config, "_walkSpeed", p => p.floatValue = walkSpeed);
            _content.Track(config);
            return config;
        }

        /// <summary>Reputation config with its default values (start 3, 7 days, 5/4/3 serve, 2 walked past, 1 left).</summary>
        public ReputationConfig Reputation()
        {
            var config = ScriptableObject.CreateInstance<ReputationConfig>();
            _content.Track(config);
            return config;
        }

        public EquipmentBuilder Equipment(string id) => new(_content, id);

        public void DestroyAll() => _content.DestroyAll();
    }
}
