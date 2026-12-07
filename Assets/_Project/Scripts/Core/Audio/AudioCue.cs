using UnityEngine;

namespace ChaiWala.Core.Audio
{
    /// <summary>A playable sound: the clip plus its own mix volume. Used for both music and sound effects.</summary>
    [CreateAssetMenu(fileName = "Cue_", menuName = "ChaiWala/Core/Audio Cue")]
    public sealed class AudioCue : ScriptableObject
    {
        [SerializeField] private AudioClip _clip;
        [SerializeField, Range(0f, 1f)] private float _volume = 1f;

        public AudioClip Clip => _clip;

        /// <summary>Per-cue volume, multiplied by the player's music or SFX setting.</summary>
        public float Volume => _volume;
    }
}
