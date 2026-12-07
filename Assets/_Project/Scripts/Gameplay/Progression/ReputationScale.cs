namespace ChaiWala.Gameplay.Progression
{
    /// <summary>Bounds of the GDD's star reputation score.</summary>
    public static class ReputationScale
    {
        public const float MinStars = 0f;
        public const float MaxStars = 5f;

        public static bool IsInRange(float stars) => stars is >= MinStars and <= MaxStars;
    }
}
