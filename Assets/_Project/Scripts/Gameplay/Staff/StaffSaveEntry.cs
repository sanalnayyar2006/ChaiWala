using UnityEngine.Scripting;

namespace ChaiWala.Gameplay.Staff
{
    /// <summary>Saved level of one employee; 0 means not hired. Members are set by reflection on load, so they are preserved from IL2CPP stripping.</summary>
    [Preserve]
    public sealed class StaffSaveEntry
    {
        [Preserve] public string StaffId { get; set; }

        [Preserve] public int Level { get; set; }
    }
}
