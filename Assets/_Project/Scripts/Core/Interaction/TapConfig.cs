using UnityEngine;

namespace ChaiWala.Core.Interaction
{
    /// <summary>Thresholds that separate a tap from a hold or a drag.</summary>
    [CreateAssetMenu(fileName = "TapConfig", menuName = "ChaiWala/Core/Tap Config")]
    public sealed class TapConfig : ScriptableObject
    {
        [Tooltip("Longest press, in seconds, that still counts as a tap.")]
        [SerializeField, Min(0.01f)] private float _maxTapDuration = 0.35f;

        [Tooltip("Furthest the pointer may move during a tap, as a fraction of screen height (resolution independent).")]
        [SerializeField, Range(0.001f, 0.2f)] private float _maxTapMovement = 0.02f;

        public float MaxTapDuration => _maxTapDuration;

        public float MaxTapMovement => _maxTapMovement;
    }
}
