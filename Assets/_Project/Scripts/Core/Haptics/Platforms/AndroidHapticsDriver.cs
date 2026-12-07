#if UNITY_ANDROID && !UNITY_EDITOR
using System;
using UnityEngine;

namespace ChaiWala.Core.Haptics.Platforms
{
    /// <summary>
    /// Android vibration through the platform Vibrator. API 29+ uses predefined system click effects;
    /// API 26-28 falls back to short one-shot pulses. Disables itself after the first native failure.
    /// Requires android.permission.VIBRATE (added by the editor's AndroidVibratePermissionPostProcessor).
    /// </summary>
    public sealed class AndroidHapticsDriver : IHapticsDriver
    {
        // android.os.Build.VERSION_CODES.Q
        private const int PredefinedEffectsMinSdk = 29;

        // android.os.VibrationEffect constants
        private const int EffectClick = 0;
        private const int EffectTick = 2;
        private const int EffectHeavyClick = 5;
        private const int DefaultAmplitude = -1;

        // Fallback pulse lengths for API 26-28, which has no predefined effects.
        private const long LightPulseMs = 10;
        private const long MediumPulseMs = 20;
        private const long HeavyPulseMs = 40;

        private readonly AndroidJavaObject _vibrator;
        private readonly AndroidJavaClass _vibrationEffect;
        private readonly bool _usePredefinedEffects;
        private bool _available;

        public AndroidHapticsDriver()
        {
            try
            {
                using var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                using var buildVersion = new AndroidJavaClass("android.os.Build$VERSION");

                _vibrator = activity.Call<AndroidJavaObject>("getSystemService", "vibrator");
                _vibrationEffect = new AndroidJavaClass("android.os.VibrationEffect");
                _usePredefinedEffects = buildVersion.GetStatic<int>("SDK_INT") >= PredefinedEffectsMinSdk;
                _available = _vibrator != null && _vibrator.Call<bool>("hasVibrator");
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Haptics unavailable: {exception.Message}");
                _available = false;
            }
        }

        public void Play(HapticStrength strength)
        {
            if (!_available)
            {
                return;
            }

            try
            {
                using var effect = _usePredefinedEffects
                    ? _vibrationEffect.CallStatic<AndroidJavaObject>("createPredefined", PredefinedEffect(strength))
                    : _vibrationEffect.CallStatic<AndroidJavaObject>("createOneShot", PulseMs(strength), DefaultAmplitude);
                _vibrator.Call("vibrate", effect);
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Haptics disabled after native failure: {exception.Message}");
                _available = false;
            }
        }

        private static int PredefinedEffect(HapticStrength strength) => strength switch
        {
            HapticStrength.Light => EffectTick,
            HapticStrength.Medium => EffectClick,
            HapticStrength.Heavy => EffectHeavyClick,
            _ => throw new ArgumentOutOfRangeException(nameof(strength), strength, null),
        };

        private static long PulseMs(HapticStrength strength) => strength switch
        {
            HapticStrength.Light => LightPulseMs,
            HapticStrength.Medium => MediumPulseMs,
            HapticStrength.Heavy => HeavyPulseMs,
            _ => throw new ArgumentOutOfRangeException(nameof(strength), strength, null),
        };
    }
}
#endif
