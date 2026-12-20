using System;
using ChaiWala.Core.Clock;
using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Reputation;
using ChaiWala.Gameplay.Upgrades;

namespace ChaiWala.UI.Hud
{
    /// <summary>Keeps the <see cref="HudView"/> in sync with the wallet, reputation, the clock and affordable upgrades.</summary>
    public sealed class HudPresenter : IDisposable
    {
        private readonly HudView _view;
        private readonly ICoinWallet _wallet;
        private readonly IGameClock _clock;
        private readonly IReputationService _reputation;
        private readonly IAffordableUpgrades _affordable;
        private int _shownMinutes = -1;
        private long _heldCoins;

        public HudPresenter(HudView view, ICoinWallet wallet, IGameClock clock, IReputationService reputation, IAffordableUpgrades affordable)
        {
            _affordable = affordable ?? throw new ArgumentNullException(nameof(affordable));
            _reputation = reputation ?? throw new ArgumentNullException(nameof(reputation));
            _view = view != null ? view : throw new ArgumentNullException(nameof(view));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));

            _wallet.Changed += OnCoinsChanged;
            _reputation.Changed += OnReputationChanged;
            _clock.DayStarted += OnDayStarted;
            _view.UpgradesClicked += OnUpgradesClicked;
            _view.PauseClicked += OnPauseClicked;
            _affordable.Changed += _view.SetAffordableUpgrades;
            _view.SetAffordableUpgrades(_affordable.Count);
            OnCoinsChanged(_wallet.Balance);
            OnReputationChanged(_reputation.Stars);
            OnDayStarted(_clock.Day);
            Tick();
        }

        /// <summary>The player asked for the upgrade screen.</summary>
        public event Action UpgradesRequested;

        public event Action PauseRequested;

        /// <summary>Shows the balance minus <paramref name="coins"/> until <see cref="ReleaseCoins"/> (coins still flying to the pill).</summary>
        public void DeferCoins(long coins)
        {
            _heldCoins += coins;
            ShowCoins();
        }

        /// <summary>Counts held coins in again and bumps the coin pill.</summary>
        public void ReleaseCoins(long coins)
        {
            _heldCoins = Math.Max(0L, _heldCoins - coins);
            ShowCoins();
            _view.BumpCoins();
        }

        /// <summary>Call every frame; the view only changes when the shown minute does.</summary>
        public void Tick()
        {
            var minutes = ClockTime.ToTotalMinutes(_clock.TimeOfDayHours);
            if (minutes == _shownMinutes)
            {
                return;
            }

            _shownMinutes = minutes;
            ClockTime.Split(minutes, out var hour, out var minute);
            _view.SetTime(hour, minute);
        }

        public void Dispose()
        {
            _wallet.Changed -= OnCoinsChanged;
            _reputation.Changed -= OnReputationChanged;
            _clock.DayStarted -= OnDayStarted;
            _view.UpgradesClicked -= OnUpgradesClicked;
            _view.PauseClicked -= OnPauseClicked;
            _affordable.Changed -= _view.SetAffordableUpgrades;
        }

        private void OnPauseClicked() => PauseRequested?.Invoke();

        private void OnUpgradesClicked() => UpgradesRequested?.Invoke();

        private void OnCoinsChanged(long balance) => ShowCoins();

        private void ShowCoins() => _view.SetCoins(_wallet.Balance - _heldCoins);

        private void OnReputationChanged(float stars) => _view.SetReputation(stars);

        private void OnDayStarted(int day) => _view.SetDay(day);
    }
}
