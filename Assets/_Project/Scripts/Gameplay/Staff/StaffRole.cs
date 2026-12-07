namespace ChaiWala.Gameplay.Staff
{
    /// <summary>
    /// What a staff member does (GDD staff system; launch roles only). Serialized as numbers:
    /// append new roles (e.g. Delivery, Manager) with a new value, never reorder or reuse one.
    /// </summary>
    public enum StaffRole
    {
        /// <summary>Helper boy (Chotu): takes orders while the player brews.</summary>
        Helper = 0,

        /// <summary>Cook / Mistri: makes snacks.</summary>
        Cook = 1,
    }
}
