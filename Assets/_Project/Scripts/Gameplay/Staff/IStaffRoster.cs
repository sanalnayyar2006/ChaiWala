using System;
using System.Collections.Generic;
using ChaiWala.Gameplay.Upgrades;

namespace ChaiWala.Gameplay.Staff
{
    /// <summary>Every employee in content with whether the player has hired them and at which level. Hiring and training cost coins; purchases are final.</summary>
    public interface IStaffRoster
    {
        /// <summary>One entry per employee, in catalog order, hired or not.</summary>
        IReadOnlyList<OwnedStaff> Staff { get; }

        /// <summary>Hiring (<see cref="UpgradeOfferKind.UnlockTier"/>) or training (<see cref="UpgradeOfferKind.LevelUp"/>) next.</summary>
        UpgradeOffer GetOffer(OwnedStaff staff);

        /// <returns>False if the offer cannot be bought or the player cannot afford it.</returns>
        bool TryBuy(OwnedStaff staff);

        event Action<OwnedStaff> Changed;
    }
}
