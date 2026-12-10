using UnityEngine.Scripting;

namespace ChaiWala.Gameplay.Rush.Snapshots
{
    [Preserve]
    public sealed class KettleSnapshot
    {
        /// <summary>Null when the kettle is empty.</summary>
        [Preserve] public string RecipeId { get; set; }

        [Preserve] public int Cups { get; set; }
    }
}
