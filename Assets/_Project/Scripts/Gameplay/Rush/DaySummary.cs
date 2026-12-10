namespace ChaiWala.Gameplay.Rush
{
    /// <summary>End-of-day results for the night count.</summary>
    public readonly struct DaySummary
    {
        public DaySummary(int day, int served, int lost, int missed, long coinsEarned, float rating, int ratedCustomers)
        {
            Rating = rating;
            RatedCustomers = ratedCustomers;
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

        /// <summary>Average stars from the day's customers; 0 when <see cref="RatedCustomers"/> is 0.</summary>
        public float Rating { get; }

        /// <summary>Customers who rated the day: served, left waiting or walked past.</summary>
        public int RatedCustomers { get; }
    }
}
