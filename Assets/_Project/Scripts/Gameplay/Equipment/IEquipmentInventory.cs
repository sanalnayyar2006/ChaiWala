using System;
using System.Collections.Generic;

namespace ChaiWala.Gameplay.Equipment
{
    /// <summary>Every equipment line in content with the player's tier and level on it.</summary>
    public interface IEquipmentInventory
    {
        /// <summary>One entry per equipment line, in catalog order, owned or not.</summary>
        IReadOnlyList<OwnedEquipment> Lines { get; }

        event Action<OwnedEquipment> Changed;
    }
}
