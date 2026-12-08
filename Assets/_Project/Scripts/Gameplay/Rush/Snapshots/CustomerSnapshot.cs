using UnityEngine.Scripting;

namespace ChaiWala.Gameplay.Rush.Snapshots
{
    [Preserve]
    public sealed class CustomerSnapshot
    {
        [Preserve] public string CustomerId { get; set; }

        [Preserve] public string OrderId { get; set; }

        [Preserve] public CustomerState State { get; set; }

        [Preserve] public float PatienceRemaining { get; set; }
    }
}
