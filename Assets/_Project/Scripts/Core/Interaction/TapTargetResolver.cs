using UnityEngine;

namespace ChaiWala.Core.Interaction
{
    /// <summary>Finds the nearest <see cref="ITappable"/> along a ray from the camera, using 3D physics.</summary>
    public sealed class TapTargetResolver
    {
        /// <summary>Hits examined per tap; far more than a stall has overlapping colliders.</summary>
        private const int MaxHits = 16;

        private const float MaxDistance = 1000f;

        private readonly RaycastHit[] _hits = new RaycastHit[MaxHits];

        /// <param name="hitPoint">Where the chosen collider was hit, or the ray origin when nothing was.</param>
        /// <returns>The nearest tappable hit, or null.</returns>
        public ITappable Resolve(Ray ray, out Vector3 hitPoint)
        {
            hitPoint = ray.origin;
            var count = Physics.RaycastNonAlloc(ray, _hits, MaxDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide);
            ITappable nearest = null;
            var nearestDistance = float.MaxValue;
            for (var index = 0; index < count; index++)
            {
                var hit = _hits[index];
                if (hit.distance >= nearestDistance)
                {
                    continue;
                }

                var tappable = hit.collider.GetComponentInParent<ITappable>();
                if (tappable != null)
                {
                    nearest = tappable;
                    nearestDistance = hit.distance;
                    hitPoint = hit.point;
                }
            }

            return nearest;
        }
    }
}
