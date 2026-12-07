using System.Collections.Generic;

namespace ChaiWala.Gameplay.Content
{
    /// <summary>Read-only lookup of shipped content by id or by type.</summary>
    public interface IContentDatabase
    {
        /// <returns>False if no content has this id, or it is not a <typeparamref name="T"/>.</returns>
        bool TryGet<T>(string id, out T definition) where T : ContentDefinition;

        /// <summary>All content of type <typeparamref name="T"/>, in catalog order.</summary>
        IReadOnlyList<T> GetAll<T>() where T : ContentDefinition;
    }
}
