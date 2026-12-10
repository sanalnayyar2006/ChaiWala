using System;
using ChaiWala.Gameplay.Equipment;

namespace ChaiWala.Gameplay.Upgrades
{
    /// <summary>Buys equipment levels and tiers with coins. Purchases are final (no refunds).</summary>
    public interface IUpgradeService
    {
        UpgradeOffer GetOffer(OwnedEquipment line);

        /// <returns>False if the offer cannot be bought or the player cannot afford it.</returns>
        bool TryBuy(OwnedEquipment line);

        event Action<OwnedEquipment> Purchased;
    }
}
