namespace ChaiWala.Core.Haptics.Platforms
{
    public static class HapticsDriverFactory
    {
        public static IHapticsDriver CreateForCurrentPlatform()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            return new AndroidHapticsDriver();
#elif UNITY_IOS && !UNITY_EDITOR
            return new IosHapticsDriver();
#else
            return new NullHapticsDriver();
#endif
        }
    }
}
