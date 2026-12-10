namespace ChaiWala.Gameplay.Stats
{
    /// <summary>Applies the player's owned effects to a base value.</summary>
    public interface IStatProvider
    {
        /// <returns>(<paramref name="baseValue"/> + all adds) × all multipliers for <paramref name="stat"/>.</returns>
        float Evaluate(StatType stat, float baseValue);
    }
}
