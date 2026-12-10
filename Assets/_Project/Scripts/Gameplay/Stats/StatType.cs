namespace ChaiWala.Gameplay.Stats
{
    /// <summary>
    /// Gameplay stats that equipment and other content can modify, taken from the GDD equipment and staff systems.
    /// Values are serialized as numbers: append new stats with a new value, never reorder or reuse one.
    /// </summary>
    public enum StatType
    {
        /// <summary>Seconds a drink takes to brew; lower is faster (stove). Multiply below 1 to speed up.</summary>
        BrewTime = 0,

        /// <summary>Orders that can brew at the same time (double burner).</summary>
        BrewSlots = 1,

        /// <summary>Ready cups the kettle line can store (kettle, deg, dispenser).</summary>
        KettleCapacity = 2,

        /// <summary>Customers who can sit at once (seating).</summary>
        Seats = 3,

        /// <summary>How many walk-in customers arrive (signage).</summary>
        WalkInRate = 4,

        /// <summary>Coins earned per sale (branded cups).</summary>
        SalePrice = 5,

        /// <summary>Reputation gained from happy customers (kulhad authenticity).</summary>
        ReputationGain = 6,

        /// <summary>How fast orders are taken (helper).</summary>
        OrderSpeed = 7,

        /// <summary>Quality of snacks made (cook).</summary>
        SnackQuality = 8,
    }
}
