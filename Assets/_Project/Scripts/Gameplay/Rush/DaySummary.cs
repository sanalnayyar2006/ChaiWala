namespace ChaiWala.Gameplay.Rush
{
    /// <summary>End-of-day results for the night count.</summary>
    public readonly struct DaySummary
    {
        public DaySummary(int day, int served, int lost, int missed, long coinsEarned)
        {
            Day = day;
            Served = served;
            Lost = lost;
            Missed = missed;
            CoinsEarned = coinsEarned;
        }

        public int Day { get; }

        public int Served { get; }

        /// <summary>Left the line: ran out of patience, or still waiting when the rush ended.</summary>
        public int Lost { get; }

        /// <summary>Walked away on arrival because the line was full.</summary>
        public int Missed { get; }

        public long CoinsEarned { get; }
    }
}
