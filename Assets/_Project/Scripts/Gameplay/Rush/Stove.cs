using System;
using ChaiWala.Gameplay.Recipes;

namespace ChaiWala.Gameplay.Rush
{
    public enum StoveState
    {
        Empty,
        Brewing,

        /// <summary>One or more cups of <see cref="Stove.Recipe"/> are waiting to be taken.</summary>
        Ready,
    }

    /// <summary>
    /// Brews one batch at a time. A batch makes one or more cups of a single recipe; cups left over
    /// after serving stay ready for the next order of the same recipe.
    /// </summary>
    public sealed class Stove
    {
        private float _elapsedSeconds;
        private float _brewSeconds;

        public StoveState State { get; private set; } = StoveState.Empty;

        public RecipeDefinition Recipe { get; private set; }

        /// <summary>Cups in the current batch: still brewing, or ready to take.</summary>
        public int Cups { get; private set; }

        /// <summary>0..1 while brewing, 1 when ready.</summary>
        public float Progress => State switch
        {
            StoveState.Brewing => Math.Min(1f, _elapsedSeconds / _brewSeconds),
            StoveState.Ready => 1f,
            _ => 0f,
        };

        internal float ElapsedSeconds => _elapsedSeconds;

        /// <summary>How long the current batch takes, fixed when it started.</summary>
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
        internal void Restore(StoveState state, RecipeDefinition recipe, float elapsedSeconds, float brewSeconds, int cups)
        {
            if (state == StoveState.Empty || recipe == null)
            {
                Clear();
                return;
            }

            Recipe = recipe;
            State = state;
            Cups = Math.Max(1, cups);
            _brewSeconds = brewSeconds > 0f && !float.IsInfinity(brewSeconds) ? brewSeconds : recipe.BrewSeconds;
            _elapsedSeconds = state == StoveState.Ready ? _brewSeconds : Math.Clamp(elapsedSeconds, 0f, _brewSeconds);
        }

        internal void StartBrew(RecipeDefinition recipe, float brewSeconds, int cups)
        {
            if (State != StoveState.Empty)
            {
                throw new InvalidOperationException($"Stove is {State}.");
            }

            if (!(brewSeconds > 0f) || float.IsInfinity(brewSeconds))
            {
                throw new ArgumentOutOfRangeException(nameof(brewSeconds), brewSeconds, "Brew time must be above 0.");
            }

            if (cups < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(cups), cups, "A batch makes at least one cup.");
            }

            Recipe = recipe != null ? recipe : throw new ArgumentNullException(nameof(recipe));
            _brewSeconds = brewSeconds;
            _elapsedSeconds = 0f;
            Cups = cups;
            State = StoveState.Brewing;
        }

        /// <summary>Takes one ready cup; the stove empties when the last one is taken.</summary>
        internal RecipeDefinition TakeCup()
        {
            if (State != StoveState.Ready)
            {
                throw new InvalidOperationException($"Stove is {State}.");
            }

            var recipe = Recipe;
            Cups--;
            if (Cups == 0)
            {
                Clear();
            }

            return recipe;
        }

        /// <summary>Throws away leftover ready cups so a different recipe can be brewed.</summary>
        internal void Discard()
        {
            if (State == StoveState.Brewing)
            {
                throw new InvalidOperationException("Cannot discard a batch that is still brewing.");
            }

            Clear();
        }

        private void Clear()
        {
            Recipe = null;
            Cups = 0;
            _brewSeconds = 0f;
            _elapsedSeconds = 0f;
            State = StoveState.Empty;
        }
    }
}
