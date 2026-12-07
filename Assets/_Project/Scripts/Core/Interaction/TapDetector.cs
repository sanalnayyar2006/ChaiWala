using System;
using UnityEngine;

namespace ChaiWala.Core.Interaction
{
    /// <summary>
    /// Decides whether a press followed by a release is a tap, using duration and movement limits.
    /// Pure logic: time and positions are supplied by the caller.
    /// </summary>
    public sealed class TapDetector
    {
        private readonly float _maxDuration;
        private readonly float _maxMovementFraction;

        private bool _tracking;
        private float _pressTime;
        private Vector2 _pressPosition;

        public TapDetector(TapConfig config)
        {
            if (config == null)
            {
                throw new ArgumentNullException(nameof(config));
            }

            _maxDuration = config.MaxTapDuration;
            _maxMovementFraction = config.MaxTapMovement;
        }

        public bool IsTracking => _tracking;

        public void Press(Vector2 screenPosition, float time)
        {
            _tracking = true;
            _pressTime = time;
            _pressPosition = screenPosition;
        }

        /// <summary>Abandons the current gesture, e.g. when it started over UI.</summary>
        public void Cancel()
        {
            _tracking = false;
        }

        /// <param name="screenHeight">Current screen height in pixels, used to scale the movement limit.</param>
        /// <returns>True if the press-release pair is a tap.</returns>
        public bool Release(Vector2 screenPosition, float time, float screenHeight)
        {
            if (!_tracking)
            {
                return false;
            }

            _tracking = false;
            var maxMovementPixels = _maxMovementFraction * screenHeight;
            var withinTime = time - _pressTime <= _maxDuration;
            var withinDistance = (screenPosition - _pressPosition).sqrMagnitude <= maxMovementPixels * maxMovementPixels;
            return withinTime && withinDistance;
        }
    }
}
