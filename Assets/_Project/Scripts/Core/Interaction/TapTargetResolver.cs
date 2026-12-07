using System.Collections.Generic;
using UnityEngine;

namespace ChaiWala.Core.Interaction
{
    /// <summary>Finds the <see cref="ITappable"/> under a world point using 2D physics.</summary>
    public sealed class TapTargetResolver
    {
        private readonly List<Collider2D> _hits = new();
        private readonly ContactFilter2D _filter = new ContactFilter2D().NoFilter();

        /// <returns>The first tappable hit, or null.</returns>
        public ITappable Resolve(Vector2 worldPoint)
        {
            _hits.Clear();
            Physics2D.OverlapPoint(worldPoint, _filter, _hits);
            foreach (var hit in _hits)
            {
                var tappable = hit.GetComponentInParent<ITappable>();
                if (tappable != null)
                {
                    return tappable;
                }
            }

            return null;
        }
    }
}
