using System;

namespace ChaiWala.Gameplay.Idle
{
    /// <summary>Coins the stall earns while the app is closed.</summary>
    public interface IIdleIncome
    {
        /// <summary>Raised after earnings were added to the wallet (the app came back from the background).</summary>
        event Action<IdleEarnings> Earned;

        /// <summary>Earnings added since the player last saw them, handed out once; null if there are none.</summary>
        IdleEarnings? TakePending();
    }
}
