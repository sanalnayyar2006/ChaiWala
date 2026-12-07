namespace ChaiWala.Core.Haptics.Platforms
{
    /// <summary>Used in the editor and on platforms without haptics.</summary>
    public sealed class NullHapticsDriver : IHapticsDriver
    {
        public void Play(HapticStrength strength)
        {
        }
    }
}
