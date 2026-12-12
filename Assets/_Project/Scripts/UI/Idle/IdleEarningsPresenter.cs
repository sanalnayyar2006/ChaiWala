using System;
using ChaiWala.Gameplay.Idle;

namespace ChaiWala.UI.Idle
{
    /// <summary>Tells the player what the stall earned while the app was closed.</summary>
    public sealed class IdleEarningsPresenter : IDisposable
    {
        private readonly IdleEarningsView _view;
        private readonly IIdleIncome _income;

        public IdleEarningsPresenter(IdleEarningsView view, IIdleIncome income)
        {
            _view = view != null ? view : throw new ArgumentNullException(nameof(view));
            _income = income ?? throw new ArgumentNullException(nameof(income));

            _view.OkClicked += _view.Hide;
            _income.Earned += Show;
            _view.Hide();
            var pending = _income.TakePending();
            if (pending.HasValue)
            {
                Show(pending.Value);
            }
        }

        public void Dispose()
        {
            _income.Earned -= Show;
            if (_view != null)
            {
                _view.OkClicked -= _view.Hide;
            }
        }

        private void Show(IdleEarnings earnings) => _view.Show(earnings.Away, earnings.Coins);
    }
}
