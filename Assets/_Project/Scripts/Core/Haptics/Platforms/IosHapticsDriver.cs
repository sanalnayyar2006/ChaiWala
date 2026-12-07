#if UNITY_IOS && !UNITY_EDITOR
using System;
using System.Runtime.InteropServices;

namespace ChaiWala.Core.Haptics.Platforms
{
    /// <summary>iOS impact feedback through the native plugin in Plugins/iOS/ChaiWalaHaptics.mm.</summary>
    public sealed class IosHapticsDriver : IHapticsDriver
    {
        // Must match the style values handled in ChaiWalaHaptics.mm.
        private const int StyleLight = 0;
        private const int StyleMedium = 1;
        private const int StyleHeavy = 2;

        [DllImport("__Internal")]
        private static extern void ChaiWala_PlayImpactHaptic(int style);

        public void Play(HapticStrength strength)
        {
            ChaiWala_PlayImpactHaptic(strength switch
            {
                HapticStrength.Light => StyleLight,
                HapticStrength.Medium => StyleMedium,
                HapticStrength.Heavy => StyleHeavy,
                _ => throw new ArgumentOutOfRangeException(nameof(strength), strength, null),
            });
        }
    }
}
#endif
