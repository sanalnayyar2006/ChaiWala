using UnityEngine.Scripting;

namespace ChaiWala.Gameplay.Rush.Snapshots
{
    [Preserve]
    public sealed class StoveSnapshot
    {
        [Preserve] public StoveState State { get; set; }

        /// <summary>Null when the stove is empty.</summary>
        [Preserve] public string RecipeId { get; set; }

        [Preserve] public float ElapsedSeconds { get; set; }

        /// <summary>Length of the batch in progress; 0 (older saves) means the recipe's base brew time.</summary>
        [Preserve] public float BrewSeconds { get; set; }

        /// <summary>Cups in the batch; older saves without it load as one cup.</summary>
        [Preserve] public int Cups { get; set; }
    }
}
