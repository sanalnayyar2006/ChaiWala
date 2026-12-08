using System;
using ChaiWala.Gameplay.Recipes;

namespace ChaiWala.Gameplay.Rush
{
    public enum StoveState
    {
        Empty,
        Brewing,
        Ready,
    }

    /// <summary>Brews one recipe at a time for its brew time.</summary>
    public sealed class Stove
    {
        private float _elapsedSeconds;

        public StoveState State { get; private set; } = StoveState.Empty;

        public RecipeDefinition Recipe { get; private set; }

        /// <summary>0..1 while brewing, 1 when ready.</summary>
        public float Progress => Recipe == null ? 0f : Math.Min(1f, _elapsedSeconds / Recipe.BrewSeconds);

        internal float ElapsedSeconds => _elapsedSeconds;

        public event Action<RecipeDefinition> BrewFinished;

        /// <summary>Puts the stove back into a saved state. A missing recipe leaves it empty.</summary>
        internal void Restore(StoveState state, RecipeDefinition recipe, float elapsedSeconds)
        {
            if (state == StoveState.Empty || recipe == null)
            {
                Recipe = null;
                _elapsedSeconds = 0f;
                State = StoveState.Empty;
                return;
            }

            Recipe = recipe;
            State = state;
            _elapsedSeconds = state == StoveState.Ready
                ? recipe.BrewSeconds
                : Math.Clamp(elapsedSeconds, 0f, recipe.BrewSeconds);
        }

        public void Tick(float deltaSeconds)
        {
            if (State != StoveState.Brewing || deltaSeconds <= 0f)
            {
                return;
            }

            _elapsedSeconds += deltaSeconds;
            if (_elapsedSeconds >= Recipe.BrewSeconds)
            {
                State = StoveState.Ready;
                BrewFinished?.Invoke(Recipe);
            }
        }

        internal void StartBrew(RecipeDefinition recipe)
        {
            if (State != StoveState.Empty)
            {
                throw new InvalidOperationException($"Stove is {State}.");
            }

            Recipe = recipe != null ? recipe : throw new ArgumentNullException(nameof(recipe));
            _elapsedSeconds = 0f;
            State = StoveState.Brewing;
        }

        internal RecipeDefinition TakeCup()
        {
            if (State != StoveState.Ready)
            {
                throw new InvalidOperationException($"Stove is {State}.");
            }

            var recipe = Recipe;
            Recipe = null;
            _elapsedSeconds = 0f;
            State = StoveState.Empty;
            return recipe;
        }
    }
}
