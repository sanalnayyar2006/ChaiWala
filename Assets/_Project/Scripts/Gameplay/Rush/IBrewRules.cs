using ChaiWala.Gameplay.Recipes;

namespace ChaiWala.Gameplay.Rush
{
    /// <summary>How long a brew takes, how many cups the kettle holds and how orders are taken, after upgrades and staff.</summary>
    public interface IBrewRules
    {
        /// <summary>Read when a brew starts; later upgrades apply from the next brew.</summary>
        float BrewSeconds(RecipeDefinition recipe);

        /// <summary>Cups the kettle can store. At least 1.</summary>
        int KettleCapacity { get; }

        /// <summary>True once a helper is hired: he takes orders, so the chai wala does not walk to the counter.</summary>
        bool HasOrderHelper { get; }

        /// <summary>How long the helper takes to take one order. Only meaningful when <see cref="HasOrderHelper"/>.</summary>
        float HelperOrderSeconds { get; }

        /// <summary>Patience fraction (0-1) a customer must still have to tip; patience stops draining once the order is taken.</summary>
        float TipMinPatience { get; }
    }
}
