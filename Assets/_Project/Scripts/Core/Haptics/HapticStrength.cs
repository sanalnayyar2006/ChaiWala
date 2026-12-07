namespace ChaiWala.Core.Haptics
{
    public enum HapticStrength
    {
        /// <summary>Frequent, subtle feedback such as taps.</summary>
        Light,

        /// <summary>Confirmations such as a completed order.</summary>
        Medium,

        /// <summary>Rare, important moments such as an upgrade or a failure.</summary>
        Heavy,
    }
}
