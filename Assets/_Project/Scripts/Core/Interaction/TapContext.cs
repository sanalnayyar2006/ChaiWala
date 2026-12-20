using UnityEngine;

namespace ChaiWala.Core.Interaction
{
    public readonly struct TapContext
    {
        public TapContext(Vector2 screenPosition, Vector3 worldPosition, ITappable target)
        {
            ScreenPosition = screenPosition;
            WorldPosition = worldPosition;
            Target = target;
        }

        public Vector2 ScreenPosition { get; }

        /// <summary>Where the tap landed on the target, or the camera ray origin when nothing was tapped.</summary>
        public Vector3 WorldPosition { get; }

        /// <summary>The tapped object, or null when empty space was tapped.</summary>
        public ITappable Target { get; }
    }
}
