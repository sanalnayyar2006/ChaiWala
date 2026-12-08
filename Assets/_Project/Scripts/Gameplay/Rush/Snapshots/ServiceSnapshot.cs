using UnityEngine.Scripting;

namespace ChaiWala.Gameplay.Rush.Snapshots
{
    [Preserve]
    public sealed class ServiceSnapshot
    {
        public const int NoCustomer = -1;

        [Preserve] public ServiceStep Step { get; set; }

        /// <summary>Queue index of the customer being served, or <see cref="NoCustomer"/>.</summary>
        [Preserve] public int CurrentCustomerIndex { get; set; } = NoCustomer;

        [Preserve] public PendingTap PendingTap { get; set; }

        /// <summary>Queue index of the customer in a remembered tap, or <see cref="NoCustomer"/>.</summary>
        [Preserve] public int PendingCustomerIndex { get; set; } = NoCustomer;
    }
}
