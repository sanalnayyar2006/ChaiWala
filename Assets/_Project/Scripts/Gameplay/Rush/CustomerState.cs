namespace ChaiWala.Gameplay.Rush
{
    public enum CustomerState
    {
        /// <summary>In line; patience is running.</summary>
        Waiting,

        /// <summary>The chai wala took their order; patience is paused.</summary>
        OrderTaken,

        Served,

        Left,
    }

    public enum CustomerLeaveReason
    {
        /// <summary>Patience ran out while waiting.</summary>
        Impatient,

        /// <summary>The rush ended before their order was taken.</summary>
        Closing,
    }
}
