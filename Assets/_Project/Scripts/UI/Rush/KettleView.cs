using System;
using ChaiWala.Core.Interaction;
using ChaiWala.Gameplay.Recipes;
using ChaiWala.Gameplay.Rush;
using TMPro;
using UnityEngine;

namespace ChaiWala.UI.Rush
{
    /// <summary>Shows what the kettle holds and how full it is, and forwards taps to the rush.</summary>
    [DisallowMultipleComponent]
    public sealed class KettleView : MonoBehaviour, ITappable
    {
        [SerializeField] private SpriteRenderer _body;
        [SerializeField] private Color _emptyColor = Color.white;
        [SerializeField] private Color _filledColor = Color.white;
        [SerializeField] private TMP_Text _contentsText;
        [Tooltip("{0} = recipe, {1} = cups inside, {2} = capacity.")]
        [SerializeField] private string _filledFormat = "{0} {1}/{2}";
        [Tooltip("{0} = capacity.")]
        [SerializeField] private string _emptyFormat = "Empty 0/{0}";

        private RushSession _session;
        private int _shownCups = -1;
        private int _shownCapacity = -1;
        private RecipeDefinition _shownRecipe;

        public void Bind(RushSession session)
        {
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _shownCups = -1;
            Refresh();
        }

        public void OnTapped(in TapContext context) => _session?.TapKettle();

        private void LateUpdate() => Refresh();

        /// <summary>Polled so capacity upgrades bought mid-rush show at once.</summary>
        private void Refresh()
        {
            if (_session == null)
            {
                return;
            }

            var kettle = _session.Kettle;
            if (kettle.Cups == _shownCups && kettle.Capacity == _shownCapacity && kettle.Recipe == _shownRecipe)
            {
                return;
            }

            _shownCups = kettle.Cups;
            _shownCapacity = kettle.Capacity;
            _shownRecipe = kettle.Recipe;
            _body.color = kettle.IsEmpty ? _emptyColor : _filledColor;
            _contentsText.text = kettle.IsEmpty
                ? string.Format(_emptyFormat, kettle.Capacity)
                : string.Format(_filledFormat, kettle.Recipe.DisplayName, kettle.Cups, kettle.Capacity);
        }
    }
}
