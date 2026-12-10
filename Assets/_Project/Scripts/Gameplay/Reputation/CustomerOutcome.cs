namespace ChaiWala.Gameplay.Reputation
{
    /// <summary>How a customer's visit ended, for their rating.</summary>
    public enum CustomerOutcome
    {
        Served,

        /// <summary>Arrived to a full line and walked away.</summary>
        WalkedPast,

        /// <summary>Gave up waiting, or was still waiting when the rush closed.</summary>
        LeftWaiting,
    }
}
