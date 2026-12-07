namespace ChaiWala.Gameplay.Stats
{
    /// <summary>How a <see cref="StatModifier"/> changes a stat. Serialized as numbers: never reorder.</summary>
    public enum StatOperation
    {
        /// <summary>Adds the value (e.g. +2 seats).</summary>
        Add = 0,

        /// <summary>Multiplies by the value (e.g. ×1.2 brew speed).</summary>
        Multiply = 1,
    }
}
