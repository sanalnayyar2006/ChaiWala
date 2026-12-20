using ChaiWala.Gameplay.Recipes;
using ChaiWala.Gameplay.Rush;

namespace ChaiWala.Tests.EditMode
{
    /// <summary>Brews at each recipe's base time; the kettle holds a set number of cups.</summary>
    public sealed class FixedBrewRules : IBrewRules
    {
        public int KettleCapacity { get; set; } = 1;

        public bool HasOrderHelper { get; set; }

        public float HelperOrderSeconds { get; set; } = 1f;

        public float TipMinPatience { get; set; } = 0.5f;

        public float BrewSeconds(RecipeDefinition recipe) => recipe.BrewSeconds;
    }
}
