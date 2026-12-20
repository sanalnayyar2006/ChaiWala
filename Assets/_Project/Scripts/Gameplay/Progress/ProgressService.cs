using System;
using System.Linq;
using ChaiWala.Core.Clock;
using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Equipment;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Reputation;
using ChaiWala.Gameplay.Rush;
using ChaiWala.Gameplay.Rush.Snapshots;
using ChaiWala.Gameplay.Staff;
using ChaiWala.Gameplay.Tutorial;

namespace ChaiWala.Gameplay.Progress
{
    public sealed class ProgressService : IProgressService
    {
        private readonly ProgressStore _store;
        private readonly ICoinWallet _wallet;
        private readonly IGameClock _clock;
        private readonly EquipmentInventory _equipment;
        private readonly ReputationService _reputation;
        private readonly StageProgression _stages;
        private readonly StaffRoster _staff;
        private readonly Func<DateTime> _utcNow;
        private readonly TutorialProgress _tutorial;
        private RushSnapshot _pendingRush;

        /// <summary>
        /// Restores the stage, clock, equipment, staff and reputation from <paramref name="loaded"/>. A rush that was still open leaves the clock
        /// paused until the rush resumes, so time does not pass outside the Game scene.
        /// </summary>
        /// <param name="wallet">Must already hold <see cref="ProgressData.Coins"/>.</param>
        public ProgressService(ProgressStore store, ProgressData loaded, ICoinWallet wallet, IGameClock clock, EquipmentInventory equipment, ReputationService reputation, StageProgression stages, StaffRoster staff, Func<DateTime> utcNow, TutorialProgress tutorial)
        {
            _tutorial = tutorial ?? throw new ArgumentNullException(nameof(tutorial));
            _utcNow = utcNow ?? throw new ArgumentNullException(nameof(utcNow));
            _staff = staff ?? throw new ArgumentNullException(nameof(staff));
            _stages = stages ?? throw new ArgumentNullException(nameof(stages));
            _reputation = reputation ?? throw new ArgumentNullException(nameof(reputation));
            _equipment = equipment ?? throw new ArgumentNullException(nameof(equipment));
            _store = store ?? throw new ArgumentNullException(nameof(store));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _clock = clock ?? throw new ArgumentNullException(nameof(clock));
            if (loaded == null)
            {
                throw new ArgumentNullException(nameof(loaded));
            }

            _stages.Restore(_store.ResolveStage(loaded.StageId));
            _equipment.Restore(loaded.Equipment);
            _staff.Restore(loaded.Staff);
            _tutorial.Restore(loaded.Tutorial);
            _reputation.Restore(loaded.ReputationDays);
            _pendingRush = loaded.Rush;

            var rushOpen = _pendingRush != null && _pendingRush.Phase == RushPhase.Open;
            _clock.Restore(loaded.Day, loaded.TimeOfDayHours, rushOpen);
            if (rushOpen)
            {
                _clock.Pause();
            }
        }

        public RushSnapshot TakePendingRush()
        {
            var rush = _pendingRush;
            _pendingRush = null;
            return rush;
        }

        public void Save(RushSnapshot rush)
        {
            _store.Write(new ProgressData
            {
                Coins = _wallet.Balance,
                Day = _clock.Day,
                TimeOfDayHours = _clock.TimeOfDayHours,
                StageId = _stages.Current.Id,
                Equipment = _equipment.Capture(),
                Staff = _staff.Capture(),
                Tutorial = _tutorial.Capture(),
                SavedAtUtcTicks = _utcNow().Ticks,
                ReputationDays = _reputation.Days.ToList(),
                Rush = rush,
            });

            // Reopening the Game scene in this session (back from the main menu) resumes from the latest save.
            _pendingRush = rush;
        }
    }
}
