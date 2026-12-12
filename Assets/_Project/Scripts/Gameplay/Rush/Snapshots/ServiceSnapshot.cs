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

        /// <summary>Recipe being brewed for the kettle, or null when no fill is in progress.</summary>
        [Preserve] public string FillRecipeId { get; set; }

        /// <summary>The ordered drink is already in his hands.</summary>
        [Preserve] public bool HasDrink { get; set; }

        /// <summary>The ordered snack is already in his hands.</summary>
        [Preserve] public bool HasSnack { get; set; }

        /// <summary>Seconds left while the helper takes the order (0 otherwise).</summary>
        [Preserve] public float HelperSecondsRemaining { get; set; }

        [Preserve] public PendingTap PendingTap { get; set; }

        /// <summary>Queue index of the customer in a remembered tap, or <see cref="NoCustomer"/>.</summary>
        [Preserve] public int PendingCustomerIndex { get; set; } = NoCustomer;
    }
}
