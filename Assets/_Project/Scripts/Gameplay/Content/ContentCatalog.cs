using System.Collections.Generic;
using UnityEngine;

namespace ChaiWala.Gameplay.Content
{
    /// <summary>
    /// The list of all content shipped with the game. Refresh it with
    /// <c>ChaiWala ▸ Content ▸ Rebuild Catalog</c> after adding or removing content assets.
    /// </summary>
    [CreateAssetMenu(fileName = "ContentCatalog", menuName = "ChaiWala/Content/Content Catalog")]
    public sealed class ContentCatalog : ScriptableObject
    {
        [SerializeField] private List<ContentDefinition> _definitions = new();

        public IReadOnlyList<ContentDefinition> Definitions => _definitions;
    }
}
