using System;
using System.Linq;
using ChaiWala.Core.Clock;
using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Equipment;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Reputation;
using ChaiWala.Gameplay.Rush;
using ChaiWala.Gameplay.Rush.Snapshots;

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
        private RushSnapshot _pendingRush;

        /// <summary>
        /// Restores the stage, clock, equipment and reputation from <paramref name="loaded"/>. A rush that was still open leaves the clock
        /// paused until the rush resumes, so time does not pass outside the Game scene.
        /// </summary>
        /// <param name="wallet">Must already hold <see cref="ProgressData.Coins"/>.</param>
        public ProgressService(ProgressStore store, ProgressData loaded, ICoinWallet wallet, IGameClock clock, EquipmentInventory equipment, ReputationService reputation, StageProgression stages)
        {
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
                ReputationDays = _reputation.Days.ToList(),
                Rush = rush,
            });
        }
    }
}
