using ChaiWala.Gameplay.Recipes;

namespace ChaiWala.Gameplay.Rush
{
    /// <summary>How long a brew takes and how many cups the kettle holds, after upgrades.</summary>
    public interface IBrewRules
    {
        /// <summary>Read when a brew starts; later upgrades apply from the next brew.</summary>
        float BrewSeconds(RecipeDefinition recipe);

        /// <summary>Cups the kettle can store. At least 1.</summary>
        int KettleCapacity { get; }
    }
}
