using System.Collections.Generic;
using UnityEngine;

namespace ChaiWala.Gameplay.Content
{
    /// <summary>
    /// Base for every authored content asset (recipes, customers, equipment, ...).
    /// <see cref="Id"/> is the permanent key that saves and other content use to refer to it,
    /// so renaming or moving the asset never breaks a save. Never change an id after release.
    /// </summary>
    public abstract class ContentDefinition : ScriptableObject
    {
        [SerializeField, Tooltip("Permanent id: lowercase letters, digits and '_'. Never change after release.")]
        private string _id;

        public string Id => _id;

        /// <summary>Adds a message for each invalid field. The validator prefixes the asset name.</summary>
        public virtual void CollectErrors(ICollection<string> errors)
        {
        }
    }
}
