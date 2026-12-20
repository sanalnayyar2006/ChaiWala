using System;
using System.Collections.Generic;
using System.Linq;
using ChaiWala.Core.Clock;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Rush;
using ChaiWala.Gameplay.Staff;
using ChaiWala.Gameplay.Tutorial;
using ChaiWala.Gameplay.Upgrades;
using ChaiWala.UI.Rush;

namespace ChaiWala.UI.Tutorial
{
    /// <summary>
    /// Teaches the game: guided first-day steps (order, brew, serve) with a prompt and pointer, then one-time
    /// info cards when a topic first matters. While a guided tap is due or a card is open, <see cref="IsHolding"/>
    /// is true and the day clock is paused, so the game loop waits for the player.
    /// </summary>
    public sealed class TutorialPresenter : IDisposable
    {
        private const int FirstDay = 1;

        private readonly TutorialView _view;
        private readonly ITutorialProgress _progress;
        private readonly TutorialConfig _config;
        private readonly RushView _rushView;
        private readonly IGameClock _clock;
        private readonly IStageProgression _stages;
        private readonly IStaffRoster _staff;
        private readonly GuidedTutorial _guided;
        private readonly Queue<TutorialTopic> _cards = new();
        private RushSession _session;
        private TutorialTopic? _openCard;
        private GuidedStep _shownStep;
        private bool _holdingClock;
        private bool _clockWasPaused;

        public TutorialPresenter(
            TutorialView view,
            ITutorialProgress progress,
            TutorialConfig config,
            RushView rushView,
            IGameClock clock,
            IStageProgression stages,
            IStaffRoster staff)
        {
            _view = view != null ? view : throw new ArgumentNullException(nameof(view));
            _progress = progress ?? throw new ArgumentNullException(nameof(progress));
            _config = config != null ? config : throw new ArgumentNullException(nameof(config));
            _rushView = rushView != null ? rushView : throw new ArgumentNullException(nameof(rushView));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            _stages = stages ?? throw new ArgumentNullException(nameof(stages));
            _staff = staff ?? throw new ArgumentNullException(nameof(staff));
            _guided = new GuidedTutorial(progress);

            _view.SkipClicked += _guided.Skip;
            _view.OkClicked += CloseCard;
            _guided.Ended += OnGuidedEnded;
            _view.HidePrompt();
            _view.HideCard();
        }

        /// <summary>The game loop should stand still: a guided tap is due or a card is open.</summary>
        public bool IsHolding => _guided.IsHolding || _openCard.HasValue;

        /// <summary>Raised when a card is dismissed, so progress can be saved.</summary>
        public event Action ProgressChanged;

        /// <param name="resumed">The rush was restored from a save rather than started.</param>
        public void SessionStarted(RushSession session, bool resumed)
        {
            _session = session ?? throw new ArgumentNullException(nameof(session));
            if (resumed || _clock.Day != FirstDay)
            {
                _progress.FinishGuided();
            }

            _guided.Begin();
            if (_progress.GuidedDone)
            {
                Enqueue(TutorialTopic.Kettle);
            }

            if (session.HasFryer)
            {
                Enqueue(TutorialTopic.Snacks);
            }
        }

        public void SummaryShown()
        {
            Enqueue(TutorialTopic.Upgrades);
            Enqueue(TutorialTopic.Reputation);
            if (_stages.Check().CanAdvance)
            {
                Enqueue(TutorialTopic.StageAdvance);
            }

            if (_staff.Staff.Any(member => _staff.GetOffer(member).Kind == UpgradeOfferKind.UnlockTier))
            {
                Enqueue(TutorialTopic.Helper);
            }
        }

        /// <summary>Call every frame the game is not paused.</summary>
        public void Tick()
        {
            if (_session != null && _guided.Step != GuidedStep.None)
            {
                _guided.Update(_session.Service, _session.Queue.Front is { State: CustomerState.Waiting });
            }

            ShowStepPrompt();
            if (_openCard == null && _cards.Count > 0)
            {
                OpenNextCard();
            }

            ApplyHold(IsHolding);
        }

        public void Dispose()
        {
            ApplyHold(false);
            if (_view != null)
            {
                _view.SkipClicked -= _guided.Skip;
                _view.OkClicked -= CloseCard;
            }

            _guided.Ended -= OnGuidedEnded;
        }

        private void Enqueue(TutorialTopic topic)
        {
            if (!_progress.HasSeen(topic) && !_cards.Contains(topic) && _openCard != topic)
            {
                _cards.Enqueue(topic);
            }
        }

        private void OpenNextCard()
        {
            while (_cards.Count > 0)
            {
                var topic = _cards.Dequeue();
                if (_progress.HasSeen(topic))
                {
                    continue;
                }

                _openCard = topic;
                _view.ShowCard(_config.CardFor(topic));
                return;
            }
        }

        private void CloseCard()
        {
            if (_openCard == null)
            {
                return;
            }

            _progress.MarkSeen(_openCard.Value);
            _openCard = null;
            _view.HideCard();
            ProgressChanged?.Invoke();
        }

        private void OnGuidedEnded()
        {
            Enqueue(TutorialTopic.Kettle);
            ProgressChanged?.Invoke();
        }

        private void ShowStepPrompt()
        {
            if (_guided.Step == _shownStep)
            {
                return;
            }

            _shownStep = _guided.Step;
            if (_shownStep == GuidedStep.None)
            {
                _view.HidePrompt();
                return;
            }

            var target = _shownStep == GuidedStep.TakeOrder ? _rushView.FrontCustomerPosition : _rushView.StovePosition;
            _view.ShowPrompt(_config.PromptFor(_shownStep), target);
        }

        private void ApplyHold(bool hold)
        {
            if (hold == _holdingClock)
            {
                return;
            }

            _holdingClock = hold;
            if (hold)
            {
                _clockWasPaused = _clock.IsPaused;
                _clock.Pause();
            }
            else if (!_clockWasPaused)
            {
                _clock.Resume();
            }
        }
    }
}
