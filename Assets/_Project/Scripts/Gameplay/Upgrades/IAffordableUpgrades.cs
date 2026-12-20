using System;

namespace ChaiWala.Gameplay.Upgrades
{
    /// <summary>How many equipment and staff upgrades the player can buy right now.</summary>
    public interface IAffordableUpgrades
    {
        int Count { get; }

        /// <summary>Raised with the new count when it changes.</summary>
        event Action<int> Changed;
    }
}
