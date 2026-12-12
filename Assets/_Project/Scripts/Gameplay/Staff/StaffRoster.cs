using System;
using System.Collections.Generic;
using ChaiWala.Gameplay.Content;
using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Upgrades;

namespace ChaiWala.Gameplay.Staff
{
    /// <summary>
    /// Hiring and training. An employee is hired once for their hire cost at their stage, starting at level 1,
    /// then trained one level at a time with coins, gated by stage like equipment levels.
    /// </summary>
    public sealed class StaffRoster : IStaffRoster
    {
        private readonly List<OwnedStaff> _staff = new();
        private readonly ICoinWallet _wallet;
        private readonly Func<StageDefinition> _currentStage;

        /// <param name="currentStage">The player's stage at the time of asking.</param>
        public StaffRoster(IContentDatabase content, ICoinWallet wallet, Func<StageDefinition> currentStage)
        {
            if (content == null)
            {
                throw new ArgumentNullException(nameof(content));
            }

            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            _currentStage = currentStage ?? throw new ArgumentNullException(nameof(currentStage));
            foreach (var definition in content.GetAll<EmployeeDefinition>())
            {
                _staff.Add(new OwnedStaff(definition));
            }
        }

        public IReadOnlyList<OwnedStaff> Staff => _staff;

        public event Action<OwnedStaff> Changed;

        public UpgradeOffer GetOffer(OwnedStaff staff)
        {
            if (staff == null)
            {
                throw new ArgumentNullException(nameof(staff));
            }

            var progression = staff.Definition.Progression;
            if (!staff.IsHired)
            {
                return Gate(staff.Definition.RequiredStage, new UpgradeOffer(UpgradeOfferKind.UnlockTier, staff.Definition.HireCost, 0, UpgradeCurve.FirstLevel, null));
            }

            if (staff.Level >= progression.Levels.MaxLevel)
            {
                return new UpgradeOffer(UpgradeOfferKind.Maxed, 0, 0, staff.Level, null);
            }

            var next = staff.Level + 1;
            return Gate(progression.RequiredStageForLevel(next), new UpgradeOffer(UpgradeOfferKind.LevelUp, progression.Levels.CostToReach(next), 0, next, null));
        }

        public bool TryBuy(OwnedStaff staff)
        {
            var offer = GetOffer(staff);
            if (!offer.CanBuy || !_wallet.TrySpend(offer.Cost))
            {
                return false;
            }

            staff.Set(offer.Level);
            Changed?.Invoke(staff);
            return true;
        }

        /// <summary>Applies saved entries. Unknown ids are ignored; levels are clamped to content.</summary>
        public void Restore(IEnumerable<StaffSaveEntry> saved)
        {
            if (saved == null)
            {
                return;
            }

            foreach (var entry in saved)
            {
                var staff = entry == null ? null : _staff.Find(candidate => candidate.Definition.Id == entry.StaffId);
                if (staff != null)
                {
                    staff.Set(Math.Clamp(entry.Level, OwnedStaff.NotHired, staff.Definition.Progression.Levels.MaxLevel));
                }
            }
        }

        public List<StaffSaveEntry> Capture()
        {
            var entries = new List<StaffSaveEntry>(_staff.Count);
            foreach (var staff in _staff)
            {
                entries.Add(new StaffSaveEntry { StaffId = staff.Definition.Id, Level = staff.Level });
            }

            return entries;
        }

        private UpgradeOffer Gate(StageDefinition required, UpgradeOffer offer)
        {
            var current = _currentStage();
            if (required != null && (current == null || current.Number < required.Number))
            {
                return new UpgradeOffer(UpgradeOfferKind.NeedsStage, offer.Cost, offer.TierIndex, offer.Level, required);
            }

            return offer;
        }
    }
}
