using UnityEngine;

namespace ChaiWala.Core.Interaction
{
    public readonly struct TapContext
    {
        public TapContext(Vector2 screenPosition, Vector2 worldPosition, ITappable target)
        {
            ScreenPosition = screenPosition;
            WorldPosition = worldPosition;
            Target = target;
        }

        public Vector2 ScreenPosition { get; }

        public Vector2 WorldPosition { get; }

        /// <summary>The tapped object, or null when empty space was tapped.</summary>
        public ITappable Target { get; }
    }
}
