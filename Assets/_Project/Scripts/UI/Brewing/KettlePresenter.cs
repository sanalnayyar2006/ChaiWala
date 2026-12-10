using System;
using System.Collections.Generic;
using ChaiWala.Gameplay.Rush;
using ChaiWala.UI.Common;

namespace ChaiWala.UI.Brewing
{
    /// <summary>
    /// Answers the rush's kettle requests: shows the recipe picker when the stove is tapped with no
    /// order (recipes the kettle cannot take are greyed out), and the empty-kettle confirm when the
    /// kettle is tapped with nothing in hand. The rush keeps running while either is open.
    /// </summary>
    public sealed class KettlePresenter : IDisposable
    {
        private readonly RecipePickerView _picker;
        private readonly ConfirmDialogView _emptyConfirm;
        private readonly List<(RecipeOptionView View, Action Click)> _options = new();
        private RushSession _session;

        public KettlePresenter(RecipePickerView picker, ConfirmDialogView emptyConfirm)
        {
            _picker = picker != null ? picker : throw new ArgumentNullException(nameof(picker));
            _emptyConfirm = emptyConfirm != null ? emptyConfirm : throw new ArgumentNullException(nameof(emptyConfirm));

            _picker.CancelClicked += Close;
            _emptyConfirm.Confirmed += EmptyKettle;
            _emptyConfirm.Cancelled += Close;
            Close();
        }

        public void Bind(RushSession session)
        {
            Unbind();
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _session.Service.FillRecipeRequested += ShowPicker;
            _session.Service.EmptyKettleRequested += ShowEmptyConfirm;
        }

        public void Unbind()
        {
            Close();
            if (_session == null)
            {
                return;
            }

            _session.Service.FillRecipeRequested -= ShowPicker;
            _session.Service.EmptyKettleRequested -= ShowEmptyConfirm;
            _session = null;
        }

        public void Close()
        {
            // Views may already be destroyed when the scene unloads before this presenter is disposed.
            if (_picker != null)
            {
                _picker.Hide();
            }

            if (_emptyConfirm != null)
            {
                _emptyConfirm.Hide();
            }
        }

        public void Dispose()
        {
            Unbind();
            if (_picker != null)
            {
                _picker.CancelClicked -= Close;
            }

            if (_emptyConfirm != null)
            {
                _emptyConfirm.Confirmed -= EmptyKettle;
                _emptyConfirm.Cancelled -= Close;
            }
            foreach (var (view, click) in _options)
            {
                if (view != null)
                {
                    view.Clicked -= click;
                }
            }
        }

        private void ShowPicker()
        {
            var recipes = _session.FillRecipes;
            for (var index = 0; index < recipes.Count; index++)
            {
                var recipe = recipes[index];
                OptionAt(index).Show(recipe.DisplayName, _session.Kettle.CanPour(recipe));
            }

            for (var index = recipes.Count; index < _options.Count; index++)
            {
                _options[index].View.gameObject.SetActive(false);
            }

            _emptyConfirm.Hide();
            _picker.Show();
        }

        private RecipeOptionView OptionAt(int index)
        {
            if (index < _options.Count)
            {
                _options[index].View.gameObject.SetActive(true);
                return _options[index].View;
            }

            var view = _picker.CreateOption();
            Action click = () => Pick(index);
            view.Clicked += click;
            _options.Add((view, click));
            return view;
        }

        private void Pick(int index)
        {
            var recipes = _session?.FillRecipes;
            if (recipes != null && index < recipes.Count)
            {
                _session.TryStartFill(recipes[index]);
            }

            Close();
        }

        private void ShowEmptyConfirm()
        {
            _picker.Hide();
            _emptyConfirm.Show();
        }

        private void EmptyKettle()
        {
            _session?.TryEmptyKettle();
            Close();
        }
    }
}
