using System;

namespace ChaiWala.Gameplay.Idle
{
    /// <summary>Coins earned while the app was closed, and how long that was (after the cap).</summary>
    public readonly struct IdleEarnings
    {
        public IdleEarnings(long coins, TimeSpan away)
        {
            Coins = coins;
            Away = away;
        }

        public long Coins { get; }

        /// <summary>Time paid for: the time away, at most the idle cap.</summary>
        public TimeSpan Away { get; }
    }
}
