using System.Collections.Generic;
using UnityEngine.Scripting;

namespace ChaiWala.Gameplay.Rush.Snapshots
{
    /// <summary>
    /// Saved state of a rush in progress, so it can resume exactly where it stopped.
    /// Content is referenced by id. Members are set by reflection on load, so they are preserved from IL2CPP stripping.
    /// </summary>
    [Preserve]
    public sealed class RushSnapshot
    {
        [Preserve] public RushPhase Phase { get; set; }

        [Preserve] public int Served { get; set; }

        [Preserve] public int Lost { get; set; }

        [Preserve] public int Missed { get; set; }

        [Preserve] public long CoinsEarned { get; set; }

        [Preserve] public int SpawnedCount { get; set; }

        [Preserve] public float SecondsUntilNextArrival { get; set; }

        [Preserve] public bool SpawnerStopped { get; set; }

        /// <summary>Total stars from customers rated so far today.</summary>
        [Preserve] public float RatingSum { get; set; }

        [Preserve] public int RatingCount { get; set; }

        /// <summary>Front of the line first.</summary>
        [Preserve] public List<CustomerSnapshot> Queue { get; set; } = new();

        [Preserve] public StoveSnapshot Stove { get; set; } = new();

        [Preserve] public StoveSnapshot Fryer { get; set; } = new();

        [Preserve] public KettleSnapshot Kettle { get; set; } = new();

        [Preserve] public CharacterSnapshot Character { get; set; } = new();

        [Preserve] public ServiceSnapshot Service { get; set; } = new();
    }
}
