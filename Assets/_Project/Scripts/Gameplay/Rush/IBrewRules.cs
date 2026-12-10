using ChaiWala.Gameplay.Recipes;

namespace ChaiWala.Gameplay.Rush
{
    /// <summary>How long a brew takes and how many cups it makes. Read when a brew starts.</summary>
    public interface IBrewRules
    {
        float BrewSeconds(RecipeDefinition recipe);

        int CupsPerBrew { get; }
    }
}
