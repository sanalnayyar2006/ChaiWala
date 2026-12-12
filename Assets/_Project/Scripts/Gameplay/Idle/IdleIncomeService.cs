using System;
using System.Linq;
using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Reputation;
using ChaiWala.Gameplay.Staff;

namespace ChaiWala.Gameplay.Idle
{
    /// <summary>
    /// Pays idle income for the time the app was closed: base coins per hour × reputation × hired staff,
    /// for at most the idle cap. Reputation counts as 1x at the neutral (starting) stars. With nobody hired
    /// there is no income, as in the GDD. Call <see cref="MarkAway"/> when the app is backgrounded and
    /// <see cref="Collect"/> when it comes back or starts.
    /// </summary>
    public sealed class IdleIncomeService : IIdleIncome
    {

        private readonly EconomyConfig _economy;
        private readonly ICoinWallet _wallet;
        private readonly IReputationService _reputation;
        private readonly IStaffRoster _staff;
        private readonly float _neutralStars;
        private readonly Func<DateTime> _utcNow;
        private DateTime? _awaySince;
        private IdleEarnings? _pending;

        /// <param name="awaySince">When the app was last open (saved with progress), or null for a new game.</param>
        /// <param name="neutralStars">Reputation that pays the base rate (1x).</param>
        public IdleIncomeService(
            EconomyConfig economy,
            ICoinWallet wallet,
            IReputationService reputation,
            IStaffRoster staff,
            float neutralStars,
            Func<DateTime> utcNow,
            DateTime? awaySince)
        {
            _economy = economy != null ? economy : throw new ArgumentNullException(nameof(economy));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _reputation = reputation ?? throw new ArgumentNullException(nameof(reputation));
            _staff = staff ?? throw new ArgumentNullException(nameof(staff));
            _utcNow = utcNow ?? throw new ArgumentNullException(nameof(utcNow));
            _neutralStars = neutralStars > 0f ? neutralStars : throw new ArgumentOutOfRangeException(nameof(neutralStars), neutralStars, "Must be above 0.");
            _awaySince = awaySince;
        }

        public event Action<IdleEarnings> Earned;

        public IdleEarnings? TakePending()
        {
            var pending = _pending;
            _pending = null;
            return pending;
        }

        public void MarkAway() => _awaySince = _utcNow();

        /// <summary>Adds what was earned since <see cref="MarkAway"/> (or the saved time at start) to the wallet.</summary>
        public void Collect()
        {
            if (_awaySince == null)
            {
                return;
            }

            var now = _utcNow();
            var away = now - _awaySince.Value;
            _awaySince = null;

            // A clock set backwards pays nothing; the cap bounds a clock set forwards.
            var paid = TimeSpan.FromHours(Math.Clamp(away.TotalHours, 0.0, _economy.IdleCapHours));
            var hired = _staff.Staff.Count(member => member.IsHired);
            var coins = (long)Math.Floor(paid.TotalHours * _economy.IdleBaseCoinsPerHour * hired * (_reputation.Stars / _neutralStars));
            if (coins <= 0)
            {
                return;
            }

            _wallet.Add(coins);
            var earnings = new IdleEarnings(coins, paid);
            _pending = earnings;
            Earned?.Invoke(earnings);
        }
    }
}
