using System;
using ChaiWala.Core.Interaction;
using ChaiWala.Gameplay.Rush;
using ChaiWala.UI.Common;
using TMPro;
using UnityEngine;

namespace ChaiWala.UI.Rush
{
    /// <summary>Shows the stove's brew progress and forwards taps to the rush.</summary>
    [DisallowMultipleComponent]
    public sealed class StoveView : MonoBehaviour, ITappable
    {
        [SerializeField] private SpriteRenderer _body;
        [SerializeField] private Color _emptyColor = Color.white;
        [SerializeField] private Color _brewingColor = Color.white;
        [SerializeField] private Color _readyColor = Color.white;
        [SerializeField] private TMP_Text _recipeText;
        [Tooltip("{0} = recipe, {1} = cups in the batch.")]
        [SerializeField] private string _batchFormat = "{0} x{1}";
        [SerializeField] private ProgressBarView _progressBar;

        private RushSession _session;
        private StoveState _shownState;
        private int _shownCups;
        private bool _hasShown;

        public void Bind(RushSession session)
        {
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _hasShown = false;
            Refresh();
        }

        public void OnTapped(in TapContext context) => _session?.TapStove();

        private void LateUpdate() => Refresh();

        private void Refresh()
        {
            if (_session == null)
            {
                return;
            }

            var stove = _session.Stove;
            if (!_hasShown || stove.State != _shownState || stove.Cups != _shownCups)
            {
                ShowState(stove);
            }

            if (stove.State == StoveState.Brewing)
            {
                _progressBar.SetFraction(stove.Progress);
            }
        }

        private void ShowState(Stove stove)
        {
            _hasShown = true;
            _shownState = stove.State;
            _shownCups = stove.Cups;
            _body.color = stove.State switch
            {
                StoveState.Brewing => _brewingColor,
                StoveState.Ready => _readyColor,
                _ => _emptyColor,
            };
            _recipeText.text = stove.Recipe == null
                ? string.Empty
                : stove.Cups > 1 ? string.Format(_batchFormat, stove.Recipe.DisplayName, stove.Cups) : stove.Recipe.DisplayName;
            _progressBar.SetVisible(stove.State != StoveState.Empty);
            _progressBar.SetFraction(stove.Progress);
        }
    }
}
