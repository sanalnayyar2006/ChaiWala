namespace ChaiWala.Core.Haptics
{
    public interface IHapticsService
    {
        /// <summary>Plays a haptic pulse if vibration is enabled in settings and supported by the device.</summary>
        void Play(HapticStrength strength);
    }
}
