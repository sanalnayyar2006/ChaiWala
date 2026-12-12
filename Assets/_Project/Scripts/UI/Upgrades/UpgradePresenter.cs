using System;
using System.Collections.Generic;
using ChaiWala.Gameplay.Economy;
using ChaiWala.Gameplay.Equipment;
using ChaiWala.Gameplay.Staff;
using ChaiWala.Gameplay.Upgrades;

namespace ChaiWala.UI.Upgrades
{
    /// <summary>Shows one row per equipment line and per employee, and buys the next upgrade, hire or training when its button is pressed.</summary>
    public sealed class UpgradePresenter : IDisposable
    {
        private readonly UpgradeScreenView _view;
        private readonly IEquipmentInventory _inventory;
        private readonly IUpgradeService _upgrades;
        private readonly IStaffRoster _staff;
        private readonly ICoinWallet _wallet;
        private readonly List<(OwnedEquipment Line, UpgradeRowView Row, Action Buy)> _rows = new();
        private readonly List<(OwnedStaff Staff, UpgradeRowView Row, Action Buy)> _staffRows = new();

        public UpgradePresenter(UpgradeScreenView view, IEquipmentInventory inventory, IUpgradeService upgrades, IStaffRoster staff, ICoinWallet wallet)
        {
            _view = view != null ? view : throw new ArgumentNullException(nameof(view));
            _inventory = inventory ?? throw new ArgumentNullException(nameof(inventory));
            _upgrades = upgrades ?? throw new ArgumentNullException(nameof(upgrades));
            _staff = staff ?? throw new ArgumentNullException(nameof(staff));
            _wallet = wallet ?? throw new ArgumentNullException(nameof(wallet));

            foreach (var line in _inventory.Lines)
            {
                var row = _view.CreateRow();
                Action buy = () => Buy(line);
                row.BuyClicked += buy;
                _rows.Add((line, row, buy));
            }

            foreach (var member in _staff.Staff)
            {
                var row = _view.CreateRow();
                Action buy = () => BuyStaff(member);
                row.BuyClicked += buy;
                _staffRows.Add((member, row, buy));
            }

            _view.CloseClicked += Close;
            _wallet.Changed += OnCoinsChanged;
            _inventory.Changed += OnEquipmentChanged;
            _staff.Changed += OnStaffChanged;
            _view.Hide();
            Refresh();
        }

        /// <summary>Raised after a successful purchase.</summary>
        public event Action Purchased;

        public void Open()
        {
            Refresh();
            _view.Show();
        }

        public void Close() => _view.Hide();

        public void Dispose()
        {
            _view.CloseClicked -= Close;
            _wallet.Changed -= OnCoinsChanged;
            _inventory.Changed -= OnEquipmentChanged;
            _staff.Changed -= OnStaffChanged;
            foreach (var (_, row, buy) in _rows)
            {
                if (row != null)
                {
                    row.BuyClicked -= buy;
                }
            }

            foreach (var (_, row, buy) in _staffRows)
            {
                if (row != null)
                {
                    row.BuyClicked -= buy;
                }
            }
        }

        private void Buy(OwnedEquipment line)
        {
            if (_upgrades.TryBuy(line))
            {
                Purchased?.Invoke();
            }
        }

        private void BuyStaff(OwnedStaff member)
        {
            if (_staff.TryBuy(member))
            {
                Purchased?.Invoke();
            }
        }

        private void OnStaffChanged(OwnedStaff member) => Refresh();

        private void OnCoinsChanged(long balance) => Refresh();

        private void OnEquipmentChanged(OwnedEquipment line) => Refresh();

        private void Refresh()
        {
            foreach (var (line, row, _) in _rows)
            {
                var offer = _upgrades.GetOffer(line);
                row.Show(line, offer, _wallet.Balance >= offer.Cost);
            }

            foreach (var (member, row, _) in _staffRows)
            {
                var offer = _staff.GetOffer(member);
                row.ShowStaff(member, offer, _wallet.Balance >= offer.Cost);
            }
        }
    }
}
