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
    }
}
