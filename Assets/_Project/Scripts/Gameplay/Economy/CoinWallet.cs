using System;

namespace ChaiWala.Gameplay.Economy
{
    public sealed class CoinWallet : ICoinWallet
    {
        public CoinWallet(long startingBalance)
        {
            if (startingBalance < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(startingBalance), startingBalance, "Balance cannot be negative.");
            }

            Balance = startingBalance;
        }

        public long Balance { get; private set; }

        public event Action<long> Changed;

        public void Add(long amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), amount, "Use TrySpend to remove coins.");
            }

            if (amount == 0)
            {
                return;
            }

            Balance = amount > long.MaxValue - Balance ? long.MaxValue : Balance + amount;
            Changed?.Invoke(Balance);
        }

        public bool TrySpend(long amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), amount, "Cannot spend a negative amount.");
            }

            if (amount > Balance)
            {
                return false;
            }

            if (amount > 0)
            {
                Balance -= amount;
                Changed?.Invoke(Balance);
            }

            return true;
        }
    }
}
