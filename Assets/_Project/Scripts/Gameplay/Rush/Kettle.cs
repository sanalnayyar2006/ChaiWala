using System;
using ChaiWala.Gameplay.Recipes;

namespace ChaiWala.Gameplay.Rush
{
    /// <summary>
    /// Stores ready cups of one recipe, poured in from the stove, so matching orders can be served
    /// without brewing. Capacity comes from <see cref="IBrewRules.KettleCapacity"/> and is read live,
    /// so an upgrade applies at once.
    /// </summary>
    public sealed class Kettle
    {
        private readonly IBrewRules _rules;

        public Kettle(IBrewRules rules)
        {
            _rules = rules ?? throw new ArgumentNullException(nameof(rules));
        }

        /// <summary>The recipe inside, or null when empty.</summary>
        public RecipeDefinition Recipe { get; private set; }

        public int Cups { get; private set; }

        public int Capacity => Math.Max(1, _rules.KettleCapacity);

        public bool IsEmpty => Cups == 0;

        public event Action Changed;

        /// <summary>True if a cup of <paramref name="recipe"/> fits: there is room, and the kettle is empty or holds the same recipe.</summary>
        public bool CanPour(RecipeDefinition recipe)
        {
            return recipe != null && Cups < Capacity && (IsEmpty || Recipe == recipe);
        }

        public bool HasCupOf(RecipeDefinition recipe) => !IsEmpty && recipe != null && Recipe == recipe;

        internal void Pour(RecipeDefinition recipe)
        {
            if (!CanPour(recipe))
            {
                throw new InvalidOperationException($"Kettle cannot take {(recipe != null ? recipe.Id : "null")}.");
            }

            Recipe = recipe;
            Cups++;
            Changed?.Invoke();
        }

        internal void TakeCup()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Kettle is empty.");
            }

            Cups--;
            if (Cups == 0)
            {
                Recipe = null;
            }

            Changed?.Invoke();
        }

        /// <summary>Throws away every cup inside.</summary>
        internal void Empty()
        {
            if (IsEmpty)
            {
                return;
            }

            Recipe = null;
            Cups = 0;
            Changed?.Invoke();
        }

        /// <summary>Puts the kettle back into a saved state. A missing recipe or no cups leaves it empty; cups are capped at capacity.</summary>
        internal void Restore(RecipeDefinition recipe, int cups)
        {
            if (recipe == null || cups <= 0)
            {
                Recipe = null;
                Cups = 0;
            }
            else
            {
                Recipe = recipe;
                Cups = Math.Min(cups, Capacity);
            }

            Changed?.Invoke();
        }
    }
}
