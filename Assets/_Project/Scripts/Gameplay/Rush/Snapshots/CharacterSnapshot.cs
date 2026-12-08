using UnityEngine.Scripting;

namespace ChaiWala.Gameplay.Rush.Snapshots
{
    /// <summary>Positions are stored as plain floats so the save format does not depend on Unity types.</summary>
    [Preserve]
    public sealed class CharacterSnapshot
    {
        [Preserve] public float X { get; set; }

        [Preserve] public float Y { get; set; }

        [Preserve] public float TargetX { get; set; }

        [Preserve] public float TargetY { get; set; }

        [Preserve] public bool IsWalking { get; set; }
    }
}
