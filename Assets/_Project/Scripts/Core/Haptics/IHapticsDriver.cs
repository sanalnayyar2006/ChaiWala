namespace ChaiWala.Core.Haptics
{
    /// <summary>Platform-specific haptic output. Implementations must never throw.</summary>
    public interface IHapticsDriver
    {
        void Play(HapticStrength strength);
    }
}
