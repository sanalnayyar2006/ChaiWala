using System;
using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Equipment;
using ChaiWala.Gameplay.Progression;
using ChaiWala.Gameplay.Staff;

namespace ChaiWala.Gameplay.Upgrades
{
    /// <summary>Counts offers that can be bought and afforded; recounts when coins, purchases, staff or the stage change.</summary>
    public sealed class AffordableUpgrades : IAffordableUpgrades
    {
        private readonly IEquipmentInventory _inventory;
        private readonly IUpgradeService _upgrades;
        private readonly IStaffRoster _staff;
        private readonly ICoinWallet _wallet;

        public AffordableUpgrades(IEquipmentInventory inventory, IUpgradeService upgrades, IStaffRoster staff, ICoinWallet wallet, IStageProgression stages)
        {
            _inventory = inventory ?? throw new ArgumentNullException(nameof(inventory));
            _upgrades = upgrades ?? throw new ArgumentNullException(nameof(upgrades));
            _staff = staff ?? throw new ArgumentNullException(nameof(staff));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));
            if (stages == null)
            {
                throw new ArgumentNullException(nameof(stages));
            }

            // App-lifetime service: subscriptions live as long as these sources do.
            _wallet.Changed += _ => Recount();
            _upgrades.Purchased += _ => Recount();
            _staff.Changed += _ => Recount();
            stages.Advanced += _ => Recount();
            Count = CountNow();
        }

        public int Count { get; private set; }

        public event Action<int> Changed;

        private void Recount()
        {
            var count = CountNow();
            if (count == Count)
            {
                return;
            }

            Count = count;
            Changed?.Invoke(count);
        }

        private int CountNow()
        {
            var count = 0;
            foreach (var line in _inventory.Lines)
            {
                count += IsAffordable(_upgrades.GetOffer(line)) ? 1 : 0;
            }

            foreach (var member in _staff.Staff)
            {
                count += IsAffordable(_staff.GetOffer(member)) ? 1 : 0;
            }

            return count;
        }

        private bool IsAffordable(UpgradeOffer offer) => offer.CanBuy && _wallet.Balance >= offer.Cost;
    }
}
