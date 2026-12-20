using System.Collections.Generic;
using ChaiWala.Gameplay.Equipment;
using ChaiWala.Gameplay.Rush.Snapshots;
using ChaiWala.Gameplay.Staff;
using ChaiWala.Gameplay.Tutorial;
using UnityEngine.Scripting;

namespace ChaiWala.Gameplay.Progress
{
    /// <summary>The player's saved progress. Members are set by reflection on load, so they are preserved from IL2CPP stripping.</summary>
    [Preserve]
    public sealed class ProgressData
    {
        [Preserve] public long Coins { get; set; }

        /// <summary>The clock's day: the day in progress if <see cref="Rush"/> is set, otherwise the last finished day (0 = none).</summary>
        [Preserve] public int Day { get; set; }

        /// <summary>In-game hour of the rush in progress; ignored when <see cref="Rush"/> is null.</summary>
        [Preserve] public float TimeOfDayHours { get; set; }

        [Preserve] public string StageId { get; set; }

        /// <summary>Tier and level per equipment line; missing lines keep their new-game state.</summary>
        [Preserve] public List<EquipmentSaveEntry> Equipment { get; set; } = new();

        /// <summary>When progress was last saved (UTC ticks); 0 for a new game. Idle income counts from here.</summary>
        [Preserve] public long SavedAtUtcTicks { get; set; }

        /// <summary>Which tutorial steps and cards the player has already seen.</summary>
        [Preserve] public TutorialSaveData Tutorial { get; set; } = new();

        /// <summary>Level per employee (0 = not hired); missing employees stay unhired.</summary>
        [Preserve] public List<StaffSaveEntry> Staff { get; set; } = new();

        /// <summary>Ratings of the last rated days, oldest first, averaged into reputation.</summary>
        [Preserve] public List<float> ReputationDays { get; set; } = new();

        /// <summary>The rush in progress when the game was saved, or null between days.</summary>
        [Preserve] public RushSnapshot Rush { get; set; }
    }
}
