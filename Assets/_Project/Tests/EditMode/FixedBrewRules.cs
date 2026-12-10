using ChaiWala.Gameplay.Recipes;
using ChaiWala.Gameplay.Rush;

namespace ChaiWala.Tests.EditMode
{
    /// <summary>Brews at each recipe's base time with a set number of cups.</summary>
    public sealed class FixedBrewRules : IBrewRules
    {
        public int CupsPerBrew { get; set; } = 1;

        public float BrewSeconds(RecipeDefinition recipe) => recipe.BrewSeconds;
    }
}
