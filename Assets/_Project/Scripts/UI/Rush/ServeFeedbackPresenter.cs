using System;
using ChaiWala.Core.Haptics;
using ChaiWala.Gameplay.Rush;
using ChaiWala.UI.Hud;

namespace ChaiWala.UI.Rush
{
    /// <summary>
    /// Plays serve feedback for the current rush: pop-ups and flying coins from <see cref="ServeFeedbackView"/>,
    /// a light haptic, and the HUD coin count held back until the first coin reaches the pill.
    /// </summary>
    public sealed class ServeFeedbackPresenter : IDisposable
    {
        private readonly ServeFeedbackView _view;
        private readonly RushView _rushView;
        private readonly HudPresenter _hud;
        private readonly IHapticsService _haptics;
        private RushSession _session;

        public ServeFeedbackPresenter(ServeFeedbackView view, RushView rushView, HudPresenter hud, IHapticsService haptics)
        {
            _view = view != null ? view : throw new ArgumentNullException(nameof(view));
            _rushView = rushView != null ? rushView : throw new ArgumentNullException(nameof(rushView));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
            _haptics = haptics ?? throw new ArgumentNullException(nameof(haptics));
            _view.CoinsLanded += _hud.ReleaseCoins;
        }

        public void Bind(RushSession session)
        {
            Unbind();
            _session = session ?? throw new ArgumentNullException(nameof(session));
            _session.Service.Served += OnServed;
        }

        /// <summary>Stops listening; coins still in flight land at once.</summary>
        public void Unbind()
        {
            if (_session != null)
            {
                _session.Service.Served -= OnServed;
                _session = null;
            }

            if (_view != null)
            {
                _view.FinishAll();
            }
        }

        public void Dispose()
        {
            Unbind();
            _view.CoinsLanded -= _hud.ReleaseCoins;
        }

        private void OnServed(Customer customer, long coins)
        {
            _hud.DeferCoins(coins);
            _haptics.Play(HapticStrength.Light);
            _view.Play(_rushView.FeedbackAnchor(customer), customer.Price, coins - customer.Price);
        }
    }
}
