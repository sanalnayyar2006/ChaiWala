using System;

namespace ChaiWala.Gameplay.Economy
{
    /// <summary>The player's coin balance.</summary>
    public interface ICoinWallet
    {
        long Balance { get; }

        /// <summary>Raised with the new balance after every change.</summary>
        event Action<long> Changed;

        void Add(long amount);

        /// <returns>False, leaving the balance unchanged, if there are not enough coins.</returns>
        bool TrySpend(long amount);
    }
}
