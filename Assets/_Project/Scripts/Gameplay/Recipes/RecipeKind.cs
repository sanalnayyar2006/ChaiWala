namespace ChaiWala.Gameplay.Recipes
{
    /// <summary>What a menu item is. Saved in content as a number: append new kinds, never reorder.</summary>
    public enum RecipeKind
    {
        /// <summary>Brewed on the stove and stored in the kettle.</summary>
        Drink,

        /// <summary>Cooked in the fryer, one at a time.</summary>
        Snack,
    }
}
