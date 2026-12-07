using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace ChaiWala.Core.Interaction
{
    /// <summary>
    /// Polls the primary pointer (touch or mouse) each frame and turns taps on the world into
    /// <see cref="ITappable"/> calls. Gestures that start over UI are ignored.
    /// </summary>
    public sealed class TapInputService : ITapInputService
    {
        private readonly TapDetector _detector;
        private readonly TapTargetResolver _resolver = new();
        private readonly List<RaycastResult> _uiHits = new();
        private PointerEventData _uiPointerData;
        private EventSystem _uiPointerDataOwner;
        private float _time;
        private bool _isEnabled = true;

        public TapInputService(TapConfig config)
        {
            _detector = new TapDetector(config);
        }

        public event Action<TapContext> Tapped;

        public bool IsEnabled
        {
            get => _isEnabled;
            set
            {
                _isEnabled = value;
                if (!value)
                {
                    _detector.Cancel();
                }
            }
        }

        /// <summary>Called once per frame by the app layer.</summary>
        public void Tick(float deltaSeconds)
        {
            _time += deltaSeconds;

            var pointer = Pointer.current;
            if (!_isEnabled || pointer == null)
            {
                return;
            }

            var screenPosition = pointer.position.ReadValue();
            if (pointer.press.wasPressedThisFrame)
            {
                if (IsOverUi(screenPosition))
                {
                    _detector.Cancel();
                }
                else
                {
                    _detector.Press(screenPosition, _time);
                }
            }

            if (pointer.press.wasReleasedThisFrame && _detector.Release(screenPosition, _time, Screen.height))
            {
                HandleTap(screenPosition);
            }
        }

        private void HandleTap(Vector2 screenPosition)
        {
            var camera = Camera.main;
            if (camera == null)
            {
                return;
            }

            Vector2 worldPosition = camera.ScreenToWorldPoint(screenPosition);
            var target = _resolver.Resolve(worldPosition);
            var context = new TapContext(screenPosition, worldPosition, target);

            target?.OnTapped(context);
            Tapped?.Invoke(context);
        }

        private bool IsOverUi(Vector2 screenPosition)
        {
            var eventSystem = EventSystem.current;
            if (eventSystem == null)
            {
                return false;
            }

            if (_uiPointerData == null || _uiPointerDataOwner != eventSystem)
            {
                _uiPointerData = new PointerEventData(eventSystem);
                _uiPointerDataOwner = eventSystem;
            }

            _uiPointerData.position = screenPosition;
            _uiHits.Clear();
            eventSystem.RaycastAll(_uiPointerData, _uiHits);
            return _uiHits.Count > 0;
        }
    }
}
