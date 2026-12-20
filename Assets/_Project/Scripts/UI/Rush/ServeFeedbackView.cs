using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace ChaiWala.UI.Rush
{
    /// <summary>
    /// Screen-space serve feedback: a tick over the served customer, "+price" and "+tip" pop-ups that rise
    /// and fade, and coins that fly into the coin pill. Clones come from inactive templates and are reused.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ServeFeedbackView : MonoBehaviour
    {
        [SerializeField] private Camera _worldCamera;
        [SerializeField, Tooltip("Full-screen rect the effects are placed in.")] private RectTransform _area;
        [SerializeField, Tooltip("Where flying coins land (the coin pill's icon).")] private RectTransform _coinTarget;
        [SerializeField] private CanvasGroup _tickTemplate;
        [SerializeField] private CanvasGroup _priceTemplate;
        [SerializeField] private CanvasGroup _tipTemplate;
        [SerializeField] private CanvasGroup _coinTemplate;
        [Tooltip("{0} = coins.")]
        [SerializeField] private string _priceFormat = "+{0}";
        [Tooltip("{0} = tip coins.")]
        [SerializeField] private string _tipFormat = "+{0} tip";
        [SerializeField, Tooltip("Screen offsets from the customer, in canvas units.")] private Vector2 _priceOffset = new(50f, 110f);
        [SerializeField] private Vector2 _tipOffset = new(-90f, 70f);
        [SerializeField, Min(1)] private int _coinsPerServe = 3;
        [SerializeField, Min(0.01f)] private float _popSeconds = 0.9f;
        [SerializeField, Min(0f)] private float _popRise = 90f;
        [SerializeField, Min(0.01f)] private float _flySeconds = 0.55f;
        [SerializeField, Min(0f)] private float _flyStagger = 0.08f;
        [SerializeField, Min(0f), Tooltip("Sideways bow of the coin path, in canvas units.")] private float _flyArc = 120f;

        private readonly Dictionary<CanvasGroup, Stack<CanvasGroup>> _pools = new();
        private readonly List<Effect> _effects = new();

        /// <summary>Raised once per serve when its first coin reaches the pill, with that serve's coins.</summary>
        public event Action<long> CoinsLanded;

        /// <param name="anchor">World position above the served customer.</param>
        public void Play(Vector3 anchor, long price, long tip)
        {
            var start = ToArea(anchor);
            Spawn(_tickTemplate, Kind.Tick, start, start, 0f, _popSeconds, 0L);
            Spawn(_priceTemplate, Kind.Pop, start + _priceOffset, start + _priceOffset, 0f, _popSeconds, 0L).Text(_priceFormat, price);
            if (tip > 0)
            {
                Spawn(_tipTemplate, Kind.Pop, start + _tipOffset, start + _tipOffset, 0f, _popSeconds, 0L).Text(_tipFormat, tip);
            }

            var target = (Vector2)_area.InverseTransformPoint(_coinTarget.position);
            for (var i = 0; i < _coinsPerServe; i++)
            {
                Spawn(_coinTemplate, Kind.Coin, start, target, i * _flyStagger, _flySeconds, i == 0 ? price + tip : 0L);
            }
        }

        /// <summary>Ends every effect at once; coins still in flight land now.</summary>
        public void FinishAll()
        {
            for (var i = _effects.Count - 1; i >= 0; i--)
            {
                End(i);
            }
        }

        private void Awake()
        {
            foreach (var template in new[] { _tickTemplate, _priceTemplate, _tipTemplate, _coinTemplate })
            {
                template.gameObject.SetActive(false);
            }
        }

        private void OnDisable() => FinishAll();

        private void Update()
        {
            var delta = Time.unscaledDeltaTime;
            for (var i = _effects.Count - 1; i >= 0; i--)
            {
                var effect = _effects[i];
                effect.Elapsed += delta;
                _effects[i] = effect;
                var t = Mathf.Clamp01((effect.Elapsed - effect.Delay) / effect.Seconds);
                if (effect.Elapsed < effect.Delay)
                {
                    continue;
                }

                effect.Group.alpha = 1f;
                Animate(effect, t);
                if (t >= 1f)
                {
                    End(i);
                }
            }
        }

        private void Animate(Effect effect, float t)
        {
            var rect = (RectTransform)effect.Group.transform;
            switch (effect.Kind)
            {
                case Kind.Tick:
                    rect.localScale = Vector3.one * Mathf.Min(1f, t * 5f);
                    effect.Group.alpha = 1f - Mathf.InverseLerp(0.6f, 1f, t);
                    break;
                case Kind.Pop:
                    rect.anchoredPosition = effect.From + Vector2.up * (_popRise * EaseOut(t));
                    rect.localScale = Vector3.one * Mathf.Min(1f, 0.6f + t * 4f);
                    effect.Group.alpha = 1f - Mathf.InverseLerp(0.6f, 1f, t);
                    break;
                default:
                    var eased = t * t;
                    var bow = Vector2.Perpendicular((effect.To - effect.From).normalized) * (_flyArc * Mathf.Sin(t * Mathf.PI));
                    rect.anchoredPosition = Vector2.LerpUnclamped(effect.From, effect.To, eased) + bow;
                    break;
            }
        }

        private Effect Spawn(CanvasGroup template, Kind kind, Vector2 from, Vector2 to, float delay, float seconds, long landing)
        {
            var group = Take(template);
            var rect = (RectTransform)group.transform;
            rect.anchoredPosition = from;
            rect.localScale = Vector3.one;
            group.alpha = delay > 0f ? 0f : 1f;
            var effect = new Effect(template, group, kind, from, to, delay, seconds, landing);
            _effects.Add(effect);
            return effect;
        }

        private void End(int index)
        {
            var effect = _effects[index];
            _effects.RemoveAt(index);
            effect.Group.gameObject.SetActive(false);
            _pools[effect.Template].Push(effect.Group);
            if (effect.Landing > 0)
            {
                CoinsLanded?.Invoke(effect.Landing);
            }
        }

        private CanvasGroup Take(CanvasGroup template)
        {
            if (!_pools.TryGetValue(template, out var pool))
            {
                pool = new Stack<CanvasGroup>();
                _pools.Add(template, pool);
            }

            var group = pool.Count > 0 ? pool.Pop() : Instantiate(template, _area);
            group.transform.SetAsLastSibling();
            group.gameObject.SetActive(true);
            return group;
        }

        private Vector2 ToArea(Vector3 world)
        {
            var screen = _worldCamera.WorldToScreenPoint(world);
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_area, screen, null, out var local);
            return local;
        }

        private static float EaseOut(float t) => 1f - (1f - t) * (1f - t);

        private enum Kind
        {
            Tick,
            Pop,
            Coin,
        }

        private struct Effect
        {
            public Effect(CanvasGroup template, CanvasGroup group, Kind kind, Vector2 from, Vector2 to, float delay, float seconds, long landing)
            {
                Template = template;
                Group = group;
                Kind = kind;
                From = from;
                To = to;
                Delay = delay;
                Seconds = seconds;
                Landing = landing;
                Elapsed = 0f;
            }

            public CanvasGroup Template { get; }

            public CanvasGroup Group { get; }

            public Kind Kind { get; }

            public Vector2 From { get; }

            public Vector2 To { get; }

            public float Delay { get; }

            public float Seconds { get; }

            /// <summary>Coins to report when this effect ends (the first coin of a serve), else 0.</summary>
            public long Landing { get; }

            public float Elapsed { get; set; }

            public void Text(string format, long value) => Group.GetComponentInChildren<TMP_Text>().text = string.Format(format, value);
        }
    }
}
