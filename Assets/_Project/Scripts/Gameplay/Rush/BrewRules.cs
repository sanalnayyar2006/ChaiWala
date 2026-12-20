using System;
using ChaiWala.Gameplay.Recipes;
using ChaiWala.Gameplay.Stats;

namespace ChaiWala.Gameplay.Rush
{
    /// <summary>Applies <see cref="StatType.BrewTime"/> and <see cref="StatType.KettleCapacity"/> to the recipe and rush config.</summary>
    public sealed class BrewRules : IBrewRules
    {
        /// <summary>Shortest brew allowed, however many speed upgrades stack up.</summary>
        private const float MinBrewSeconds = 0.05f;

        /// <summary>Absorbs float error so 1 + 1 cups is never read as 1.999.</summary>
        private const float CupRoundingTolerance = 0.001f;

        private readonly IStatProvider _stats;
        private readonly RushConfig _config;

        public BrewRules(IStatProvider stats, RushConfig config)
        {
            _stats = stats ?? throw new ArgumentNullException(nameof(stats));
            _config = config != null ? config : throw new ArgumentNullException(nameof(config));
        }

        public int KettleCapacity
        {
            get
            {
                var cups = _stats.Evaluate(StatType.KettleCapacity, _config.KettleCapacity);
                return Math.Max(1, (int)Math.Floor(cups + CupRoundingTolerance));
            }
        }

        /// <summary>Order speed is 0 with nobody hired, so a helper is present exactly when it is above 0.</summary>
        private float OrderSpeed => _stats.Evaluate(StatType.OrderSpeed, 0f);

        public bool HasOrderHelper => OrderSpeed > 0f;

        public float TipMinPatience => _config.TipMinPatience;

        public float HelperOrderSeconds => HasOrderHelper ? _config.HelperOrderSeconds / OrderSpeed : _config.HelperOrderSeconds;

        public float BrewSeconds(RecipeDefinition recipe)
        {
            if (recipe == null)
            {
                throw new ArgumentNullException(nameof(recipe));
            }

            return Math.Max(MinBrewSeconds, _stats.Evaluate(StatType.BrewTime, recipe.BrewSeconds));
        }
    }
}
