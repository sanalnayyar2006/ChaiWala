using UnityEngine;

namespace ChaiWala.UI.Common
{
    /// <summary>
    /// World-space bar made of a sprite fill that shrinks toward its left edge. The fill's
    /// scale and position as authored in the scene are taken as "full".
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ProgressBarView : MonoBehaviour
    {
        [SerializeField] private Transform _fill;
        [SerializeField] private SpriteRenderer _fillRenderer;
        [SerializeField] private Gradient _fillColor = new();

        private Vector3 _fullScale;
        private Vector3 _fullPosition;
        private bool _captured;

        /// <param name="fraction">0 = empty, 1 = full; clamped.</param>
        public void SetFraction(float fraction)
        {
            CaptureFull();
            fraction = Mathf.Clamp01(fraction);

            var scale = _fullScale;
            scale.x *= fraction;
            _fill.localScale = scale;

            var position = _fullPosition;
            position.x -= _fullScale.x * (1f - fraction) * 0.5f;
            _fill.localPosition = position;

            _fillRenderer.color = _fillColor.Evaluate(fraction);
        }

        public void SetVisible(bool visible)
        {
            if (gameObject.activeSelf != visible)
            {
                gameObject.SetActive(visible);
            }
        }

        private void Awake() => CaptureFull();

        private void CaptureFull()
        {
            if (_captured)
            {
                return;
            }

            _fullScale = _fill.localScale;
            _fullPosition = _fill.localPosition;
            _captured = true;
        }
    }
}
