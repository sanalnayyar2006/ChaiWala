using UnityEngine.Scripting;

namespace ChaiWala.Core.Settings
{
    /// <summary>Saved player settings. Members are set by reflection on load, so they are preserved from IL2CPP stripping.</summary>
    [Preserve]
    public sealed class SettingsData
    {
        /// <summary>0 (muted) to 1 (full).</summary>
        [Preserve] public float MusicVolume { get; set; }

        /// <summary>0 (muted) to 1 (full).</summary>
        [Preserve] public float SfxVolume { get; set; }

        [Preserve] public bool VibrationEnabled { get; set; }
    }
}
