namespace ChaiWala.Gameplay.Progression
{
    /// <summary>Whether the player can move up to the next stage, and which requirements are still missing.</summary>
    public readonly struct StageAdvanceCheck
    {
        public StageAdvanceCheck(StageDefinition next, bool reputationMet, bool coinsMet)
        {
            Next = next;
            ReputationMet = reputationMet;
            CoinsMet = coinsMet;
        }

        /// <summary>The stage to move up to; null at the final stage.</summary>
        public StageDefinition Next { get; }

        public bool ReputationMet { get; }

        public bool CoinsMet { get; }

        public bool IsFinalStage => Next == null;

        public bool CanAdvance => Next != null && ReputationMet && CoinsMet;
    }
}
