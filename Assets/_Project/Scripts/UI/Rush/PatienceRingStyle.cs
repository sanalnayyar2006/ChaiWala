using System;
using UnityEngine;

namespace ChaiWala.UI.Rush
{
    /// <summary>Patience ring colours: green, then orange, then red with an alert near the end.</summary>
    [Serializable]
    public sealed class PatienceRingStyle
    {
        [SerializeField, Range(0f, 1f), Tooltip("Below this fraction the ring turns orange.")] private float _warnBelow = 0.5f;
        [SerializeField, Range(0f, 1f), Tooltip("Below this fraction the ring turns red and shakes.")] private float _lowBelow = 0.25f;
        [SerializeField] private Color _okColor = new(0.361f, 0.761f, 0.267f);
        [SerializeField] private Color _warnColor = new(1f, 0.682f, 0.239f);
        [SerializeField] private Color _lowColor = new(0.878f, 0.325f, 0.227f);

        public PatienceRingStyle()
        {
        }

        public PatienceRingStyle(float warnBelow, float lowBelow, Color okColor, Color warnColor, Color lowColor)
        {
            _warnBelow = warnBelow;
            _lowBelow = lowBelow;
            _okColor = okColor;
            _warnColor = warnColor;
            _lowColor = lowColor;
        }

        public Color ColorFor(float fraction) => IsLow(fraction) ? _lowColor : fraction < _warnBelow ? _warnColor : _okColor;

        public bool IsLow(float fraction) => fraction < _lowBelow;
    }
}
