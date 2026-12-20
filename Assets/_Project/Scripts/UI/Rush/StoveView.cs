using System;
using ChaiWala.Core.Interaction;
using ChaiWala.Gameplay.Rush;
using ChaiWala.UI.Common;
using UnityEngine;

namespace ChaiWala.UI.Rush
{
    /// <summary>Shows a cooking station's progress (the stove or the fryer) and forwards taps to the rush.</summary>
    [DisallowMultipleComponent]
    public sealed class StoveView : MonoBehaviour, ITappable
    {
        [SerializeField] private bool _isFryer;
        [SerializeField] private Renderer _body;
        [SerializeField] private Color _emptyColor = Color.white;
        [SerializeField] private Color _brewingColor = Color.white;
        [SerializeField] private Color _readyColor = Color.white;
        [SerializeField, Tooltip("Brew progress, with the recipe inside.")] private TimeRingView _ring;
        [SerializeField] private Color _ringColor = new(1f, 0.682f, 0.239f);

        private RushSession _session;
        private StoveState _shownState;
        private bool _hasShown;

        public void Bind(RushSession session)
        {
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _hasShown = false;
            Refresh();
        }

        public void OnTapped(in TapContext context)
        {
            if (_isFryer)
            {
                _session?.TapFryer();
            }
            else
            {
                _session?.TapStove();
            }
        }

        private void LateUpdate() => Refresh();

        private void Refresh()
        {
            if (_session == null)
            {
                return;
            }

            var stove = _isFryer ? _session.Fryer : _session.Stove;
            if (!_hasShown || stove.State != _shownState)
            {
                ShowState(stove);
            }

            if (stove.State == StoveState.Brewing)
            {
                _ring.SetFill(stove.Progress, _ringColor);
            }
        }

        private void ShowState(Stove stove)
        {
            _hasShown = true;
            _shownState = stove.State;
            RendererTint.Set(_body, stove.State switch
            {
                StoveState.Brewing => _brewingColor,
                StoveState.Ready => _readyColor,
                _ => _emptyColor,
            });
            _ring.SetVisible(stove.State != StoveState.Empty);
            _ring.SetIcons(stove.Recipe != null ? stove.Recipe.Icon : null, null);
            _ring.SetFill(stove.Progress, _ringColor);
        }
    }
}
