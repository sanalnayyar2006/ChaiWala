namespace ChaiWala.Core.Randomness
{
    /// <summary>Random numbers behind an interface, so gameplay stays deterministic in tests.</summary>
    public interface IRandomSource
    {
        /// <returns>A value in [min, max].</returns>
        float Range(float minInclusive, float maxInclusive);

        /// <returns>A value in [min, max).</returns>
        int Range(int minInclusive, int maxExclusive);
    }
}
