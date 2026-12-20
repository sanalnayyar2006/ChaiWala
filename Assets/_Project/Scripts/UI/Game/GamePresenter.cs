using System;
using ChaiWala.Core.Lifecycle;
using ChaiWala.Gameplay.Content;
using ChaiWala.Gameplay.Progress;
using ChaiWala.Gameplay.Reputation;
using ChaiWala.Gameplay.Rush;
using ChaiWala.Gameplay.Rush.Snapshots;
using ChaiWala.UI.Brewing;
using ChaiWala.UI.Hud;
using ChaiWala.UI.Pause;
using ChaiWala.UI.Rush;
using ChaiWala.UI.Summary;
using ChaiWala.UI.Tutorial;
using ChaiWala.UI.Upgrades;
using UnityEngine;

namespace ChaiWala.UI.Game
{
    /// <summary>
    /// Runs the day loop on the Game scene: resumes a saved rush or starts a new day, ticks it, records
    /// the day's rating into reputation, saves and shows the summary when it finishes, and starts the next day when the player asks. The rush
    /// in progress is saved whenever the app is suspended, an upgrade is bought or the stall moves up a stage
    /// (offered on the day summary). The upgrade screen
    /// opens from the HUD (the rush keeps running) or from the day summary. Kettle popups follow the current rush.
    /// </summary>
    public sealed class GamePresenter : IDisposable
    {
        private readonly RushView _rushView;
        private readonly HudPresenter _hud;
        private readonly DaySummaryView _summaryView;
        private readonly UpgradePresenter _upgrades;
        private readonly KettlePresenter _kettle;
        private readonly StagePresenter _stage;
        private readonly PausePresenter _pause;
        private readonly TutorialPresenter _tutorial;
        private readonly ServeFeedbackPresenter _serveFeedback;
        private readonly Func<RushSession> _createSession;
        private readonly IProgressService _progress;
        private readonly IContentDatabase _content;
        private readonly IAppLifecycle _lifecycle;
        private readonly IReputationService _reputation;
        private RushSession _session;

        /// <param name="createSession">Creates a fresh, unstarted rush for each day.</param>
        public GamePresenter(
            RushView rushView,
            HudPresenter hud,
            DaySummaryView summaryView,
            UpgradePresenter upgrades,
            KettlePresenter kettle,
            TutorialPresenter tutorial,
            StagePresenter stage,
            PausePresenter pause,
            ServeFeedbackPresenter serveFeedback,
            Func<RushSession> createSession,
            IProgressService progress,
            IContentDatabase content,
            IAppLifecycle lifecycle,
            IReputationService reputation)
        {
            _reputation = reputation ?? throw new ArgumentNullException(nameof(reputation));
            _rushView = rushView != null ? rushView : throw new ArgumentNullException(nameof(rushView));
            _hud = hud ?? throw new ArgumentNullException(nameof(hud));
            _summaryView = summaryView != null ? summaryView : throw new ArgumentNullException(nameof(summaryView));
            _upgrades = upgrades ?? throw new ArgumentNullException(nameof(upgrades));
            _kettle = kettle ?? throw new ArgumentNullException(nameof(kettle));
            _stage = stage ?? throw new ArgumentNullException(nameof(stage));
            _tutorial = tutorial ?? throw new ArgumentNullException(nameof(tutorial));
            _pause = pause ?? throw new ArgumentNullException(nameof(pause));
            _serveFeedback = serveFeedback ?? throw new ArgumentNullException(nameof(serveFeedback));
            _createSession = createSession ?? throw new ArgumentNullException(nameof(createSession));
            _progress = progress ?? throw new ArgumentNullException(nameof(progress));
            _content = content ?? throw new ArgumentNullException(nameof(content));
            _lifecycle = lifecycle ?? throw new ArgumentNullException(nameof(lifecycle));

            _summaryView.NextDayClicked += StartDay;
            _summaryView.UpgradesClicked += _upgrades.Open;
            _hud.UpgradesRequested += _upgrades.Open;
            _upgrades.Purchased += SaveProgress;
            _stage.Advanced += SaveProgress;
            _hud.PauseRequested += _pause.Pause;
            _pause.LeavingToMenu += SaveProgress;
            _tutorial.ProgressChanged += SaveProgress;
            _lifecycle.Suspending += SaveProgress;
        }

        /// <summary>Resumes the saved rush if there is one, otherwise starts the next day.</summary>
        public void Begin()
        {
            var savedRush = _progress.TakePendingRush();
            if (savedRush == null)
            {
                StartDay();
                return;
            }

            var resumed = OpenSession();
            resumed.Resume(savedRush, _content);
            _tutorial.SessionStarted(resumed, true);
        }

        public void StartDay()
        {
            _upgrades.Close();
            _stage.Close();
            var session = OpenSession();
            session.Start();
            _tutorial.SessionStarted(session, false);
        }

        public void Tick(float deltaSeconds)
        {
            if (_pause.IsPaused)
            {
                return;
            }

            _tutorial.Tick();
            if (_tutorial.IsHolding)
            {
                return;
            }

            _session?.Tick(deltaSeconds);
            _hud.Tick();
        }

        public void Dispose()
        {
            _summaryView.NextDayClicked -= StartDay;
            _summaryView.UpgradesClicked -= _upgrades.Open;
            _hud.UpgradesRequested -= _upgrades.Open;
            _upgrades.Purchased -= SaveProgress;
            _stage.Advanced -= SaveProgress;
            _hud.PauseRequested -= _pause.Pause;
            _pause.LeavingToMenu -= SaveProgress;
            _tutorial.ProgressChanged -= SaveProgress;
            _lifecycle.Suspending -= SaveProgress;
            EndSession();
            _serveFeedback.Dispose();
            _tutorial.Dispose();
            _pause.Dispose();
            _stage.Dispose();
            _kettle.Dispose();
            _upgrades.Dispose();
            _hud.Dispose();
        }

        private RushSession OpenSession()
        {
            EndSession();
            _summaryView.Hide();

            _session = _createSession();
            _session.Finished += OnRushFinished;
            _rushView.Bind(_session);
            _kettle.Bind(_session);
            _serveFeedback.Bind(_session);
            return _session;
        }

        private void OnRushFinished(DaySummary summary)
        {
            _kettle.Unbind();
            var before = _reputation.Stars;
            _reputation.RecordDay(summary.Rating, summary.RatedCustomers);
            Save(null);
            _summaryView.Show(summary, before, _reputation.Stars);
            _tutorial.SummaryShown();
        }

        private void SaveProgress()
        {
            Save(_session?.CaptureSnapshot());
        }

        private void Save(RushSnapshot rush)
        {
            try
            {
                _progress.Save(rush);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }

        private void EndSession()
        {
            if (_session == null)
            {
                return;
            }

            _kettle.Unbind();
            _serveFeedback.Unbind();
            _session.Finished -= OnRushFinished;
            _session.Dispose();
            _session = null;
        }
    }
}
