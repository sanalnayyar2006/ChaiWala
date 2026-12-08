using System;
using ChaiWala.Gameplay.Rush;
using ChaiWala.UI.Summary;
using ChaiWala.UI.Hud;
using ChaiWala.UI.Rush;

namespace ChaiWala.UI.Game
{
    /// <summary>
    /// Runs the day loop on the Game scene: starts a rush, ticks it, shows the summary when it
    /// finishes and starts the next day when the player asks.
    /// </summary>
    public sealed class GamePresenter : IDisposable
    {
        private readonly RushView _rushView;
        private readonly HudPresenter _hud;
        private readonly DaySummaryView _summaryView;
        private readonly Func<RushSession> _createSession;
        private RushSession _session;

        /// <param name="createSession">Creates a fresh, unstarted rush for each day.</param>
        public GamePresenter(RushView rushView, HudPresenter hud, DaySummaryView summaryView, Func<RushSession> createSession)
        {
            _rushView = rushView != null ? rushView : throw new ArgumentNullException(nameof(rushView));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
            _summaryView = summaryView != null ? summaryView : throw new ArgumentNullException(nameof(summaryView));
            _createSession = createSession ?? throw new ArgumentNullException(nameof(createSession));

            _summaryView.NextDayClicked += StartDay;
        }

        public void StartDay()
        {
            EndSession();
            _summaryView.Hide();

            _session = _createSession();
            _session.Finished += OnRushFinished;
            _rushView.Bind(_session);
            _session.Start();
        }

        public void Tick(float deltaSeconds)
        {
            _session?.Tick(deltaSeconds);
            _hud.Tick();
        }

        public void Dispose()
        {
            _summaryView.NextDayClicked -= StartDay;
            EndSession();
            _hud.Dispose();
        }

        private void OnRushFinished(DaySummary summary) => _summaryView.Show(summary);

        private void EndSession()
        {
            if (_session == null)
            {
                return;
            }

            _session.Finished -= OnRushFinished;
            _session.Dispose();
            _session = null;
        }
    }
}
