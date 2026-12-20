using UnityEngine;
using UnityEngine.UI;

namespace ChaiWala.UI.Common
{
    /// <summary>
    /// World-space ring that drains or fills with time (patience or brew progress), with up to two
    /// icons in its bubble, a "?" when there is nothing to show yet, and a shaking "!" alert.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TimeRingView : MonoBehaviour
    {
        [SerializeField] private RectTransform _shakeRoot;
        [SerializeField, Tooltip("Image set to Filled / Radial 360.")] private Image _fill;
        [SerializeField] private Image _icon;
        [SerializeField] private Image _secondIcon;
        [SerializeField, Tooltip("Shown when there is no icon to show.")] private GameObject _unknownMark;
        [SerializeField] private GameObject _alertBadge;
        [SerializeField, Min(0f)] private float _shakeDegrees = 6f;
        [SerializeField, Min(0.01f)] private float _shakeSeconds = 0.45f;

        private bool _alert;

        public void SetVisible(bool visible)
        {
            if (gameObject.activeSelf != visible)
            {
                gameObject.SetActive(visible);
            }
        }

        /// <param name="fraction">0 = empty, 1 = full; clamped.</param>
        public void SetFill(float fraction, Color color)
        {
            _fill.fillAmount = Mathf.Clamp01(fraction);
            _fill.color = color;
        }

        /// <summary>Both null shows the "?" mark.</summary>
        public void SetIcons(Sprite main, Sprite second)
        {
            ShowIcon(_icon, main);
            ShowIcon(_secondIcon, second);
            _unknownMark.SetActive(main == null && second == null);
        }

        public void SetAlert(bool alert)
        {
            if (_alert == alert)
            {
                return;
            }

            _alert = alert;
            _alertBadge.SetActive(alert);
            if (!alert)
            {
                _shakeRoot.localRotation = Quaternion.identity;
            }
        }

        private void Awake() => _alertBadge.SetActive(_alert);

        private void Update()
        {
            if (_alert)
            {
                var angle = Mathf.Sin(Time.time * 2f * Mathf.PI / _shakeSeconds) * _shakeDegrees;
                _shakeRoot.localRotation = Quaternion.Euler(0f, 0f, angle);
            }
        }

        private static void ShowIcon(Image image, Sprite sprite)
        {
            image.sprite = sprite;
            image.gameObject.SetActive(sprite != null);
        }
    }
}
