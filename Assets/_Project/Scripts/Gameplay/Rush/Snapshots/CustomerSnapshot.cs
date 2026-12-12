using UnityEngine.Scripting;

namespace ChaiWala.Gameplay.Rush.Snapshots
{
    [Preserve]
    public sealed class CustomerSnapshot
    {
        [Preserve] public string CustomerId { get; set; }

        /// <summary>The drink ordered; null for a snack-only order.</summary>
        [Preserve] public string OrderId { get; set; }

        /// <summary>The snack ordered; null (also in older saves) for a drink-only order.</summary>
        [Preserve] public string SnackId { get; set; }

        [Preserve] public CustomerState State { get; set; }

        [Preserve] public float PatienceRemaining { get; set; }
    }
}
