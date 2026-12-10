using System;
using ChaiWala.Gameplay.Recipes;

namespace ChaiWala.Gameplay.Rush
{
    public enum StoveState
    {
        Empty,
        Brewing,

        /// <summary>The cup of <see cref="Stove.Recipe"/> is waiting to be taken.</summary>
        Ready,
    }

    /// <summary>Brews one cup of one recipe at a time.</summary>
    public sealed class Stove
    {
        private float _elapsedSeconds;
        private float _brewSeconds;

        public StoveState State { get; private set; } = StoveState.Empty;

        public RecipeDefinition Recipe { get; private set; }

        /// <summary>0..1 while brewing, 1 when ready.</summary>
        public float Progress => State switch
        {
            StoveState.Brewing => Math.Min(1f, _elapsedSeconds / _brewSeconds),
            StoveState.Ready => 1f,
            _ => 0f,
        };

        internal float ElapsedSeconds => _elapsedSeconds;

        /// <summary>How long the current brew takes, fixed when it started.</summary>
        internal float BrewSeconds => _brewSeconds;

        public event Action<RecipeDefinition> BrewFinished;

        public void Tick(float deltaSeconds)
        {
            if (State != StoveState.Brewing || deltaSeconds <= 0f)
            {
                return;
            }

            _elapsedSeconds += deltaSeconds;
            if (_elapsedSeconds >= _brewSeconds)
            {
                State = StoveState.Ready;
                BrewFinished?.Invoke(Recipe);
            }
        }

        /// <summary>Puts the stove back into a saved state. A missing recipe leaves it empty.</summary>
        internal void Restore(StoveState state, RecipeDefinition recipe, float elapsedSeconds, float brewSeconds)
        {
            if (state == StoveState.Empty || recipe == null)
            {
                Clear();
                return;
            }

            Recipe = recipe;
            State = state;
            _brewSeconds = brewSeconds > 0f && !float.IsInfinity(brewSeconds) ? brewSeconds : recipe.BrewSeconds;
            _elapsedSeconds = state == StoveState.Ready ? _brewSeconds : Math.Clamp(elapsedSeconds, 0f, _brewSeconds);
        }

        internal void StartBrew(RecipeDefinition recipe, float brewSeconds)
        {
            if (State != StoveState.Empty)
            {
                throw new InvalidOperationException($"Stove is {State}.");
            }

            if (!(brewSeconds > 0f) || float.IsInfinity(brewSeconds))
            {
                throw new ArgumentOutOfRangeException(nameof(brewSeconds), brewSeconds, "Brew time must be above 0.");
            }

            Recipe = recipe != null ? recipe : throw new ArgumentNullException(nameof(recipe));
            _brewSeconds = brewSeconds;
            _elapsedSeconds = 0f;
            State = StoveState.Brewing;
        }

        /// <summary>Takes the ready cup and empties the stove.</summary>
        internal RecipeDefinition TakeCup()
        {
            if (State != StoveState.Ready)
            {
                throw new InvalidOperationException($"Stove is {State}.");
            }

            var recipe = Recipe;
            Clear();
            return recipe;
        }

        private void Clear()
        {
            Recipe = null;
            _brewSeconds = 0f;
            _elapsedSeconds = 0f;
            State = StoveState.Empty;
        }
    }
}
