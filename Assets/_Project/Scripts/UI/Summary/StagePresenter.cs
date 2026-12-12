using System;
using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Reputation;
using ChaiWala.UI.Common;

namespace ChaiWala.UI.Summary
{
    /// <summary>
    /// Keeps the stage view in step with coins and reputation, and moves the stall up after the
    /// player confirms spending the coins.
    /// </summary>
    public sealed class StagePresenter : IDisposable
    {
        private readonly StageAdvanceView _view;
        private readonly ConfirmDialogView _confirm;
        private readonly IStageProgression _stages;
        private readonly ICoinWallet _wallet;
        private readonly IReputationService _reputation;

        public StagePresenter(StageAdvanceView view, ConfirmDialogView confirm, IStageProgression stages, ICoinWallet wallet, IReputationService reputation)
        {
            _view = view != null ? view : throw new ArgumentNullException(nameof(view));
            _confirm = confirm != null ? confirm : throw new ArgumentNullException(nameof(confirm));
            _stages = stages ?? throw new ArgumentNullException(nameof(stages));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _reputation = reputation ?? throw new ArgumentNullException(nameof(reputation));

            _view.AdvanceClicked += AskToAdvance;
            _confirm.Confirmed += Advance;
            _confirm.Cancelled += Close;
            _wallet.Changed += OnCoinsChanged;
            _reputation.Changed += OnReputationChanged;
            Close();
            Refresh();
        }

        /// <summary>Raised after the stall moves up a stage.</summary>
        public event Action Advanced;

        public void Close()
        {
            // The view may already be destroyed when the scene unloads before this presenter is disposed.
            if (_confirm != null)
            {
                _confirm.Hide();
            }
        }

        public void Dispose()
        {
            Close();
            _wallet.Changed -= OnCoinsChanged;
            _reputation.Changed -= OnReputationChanged;
            if (_view != null)
            {
                _view.AdvanceClicked -= AskToAdvance;
            }

            if (_confirm != null)
            {
                _confirm.Confirmed -= Advance;
                _confirm.Cancelled -= Close;
            }
        }

        private void Refresh()
        {
            _view.ShowStage(_stages.Current.DisplayName);
            var check = _stages.Check();
            if (check.IsFinalStage)
            {
                _view.ShowFinalStage();
                return;
            }

            _view.ShowNext(check.Next.DisplayName, check.Next.RequiredReputation, check.Next.RequiredCoins, check.CanAdvance);
        }

        private void AskToAdvance()
        {
            if (_stages.Check().CanAdvance)
            {
                _confirm.Show();
            }
        }

        private void Advance()
        {
            Close();
            if (!_stages.TryAdvance())
            {
                return;
            }

            Refresh();
            Advanced?.Invoke();
        }

        private void OnCoinsChanged(long balance) => Refresh();

        private void OnReputationChanged(float stars) => Refresh();
    }
}
