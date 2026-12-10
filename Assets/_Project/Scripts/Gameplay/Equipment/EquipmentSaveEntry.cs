using UnityEngine.Scripting;

namespace ChaiWala.Gameplay.Equipment
{
    /// <summary>Saved tier and level of one equipment line. Members are set by reflection on load, so they are preserved from IL2CPP stripping.</summary>
    [Preserve]
    public sealed class EquipmentSaveEntry
    {
        [Preserve] public string EquipmentId { get; set; }

        [Preserve] public int TierIndex { get; set; }

        [Preserve] public int Level { get; set; }
    }
}
