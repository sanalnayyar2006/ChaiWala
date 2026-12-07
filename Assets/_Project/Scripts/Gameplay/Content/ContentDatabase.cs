using System;
using System.Collections.Generic;

namespace ChaiWala.Gameplay.Content
{
    /// <summary>
    /// Indexes a validated <see cref="ContentCatalog"/>. Construction fails fast with a
    /// <see cref="ContentValidationException"/> so broken content never reaches gameplay.
    /// </summary>
    public sealed class ContentDatabase : IContentDatabase
    {
        private readonly ContentCatalog _catalog;
        private readonly Dictionary<string, ContentDefinition> _byId = new();
        private readonly Dictionary<Type, object> _byType = new();

        public ContentDatabase(ContentCatalog catalog, IReadOnlyList<IContentRule> rules)
        {
            _catalog = catalog != null ? catalog : throw new ArgumentNullException(nameof(catalog));

            var errors = ContentValidator.Validate(catalog, rules);
            if (errors.Count > 0)
            {
                throw new ContentValidationException(errors);
            }

            foreach (var definition in catalog.Definitions)
            {
                _byId.Add(definition.Id, definition);
            }
        }

        public bool TryGet<T>(string id, out T definition) where T : ContentDefinition
        {
            if (id != null && _byId.TryGetValue(id, out var found) && found is T typed)
            {
                definition = typed;
                return true;
            }

            definition = null;
            return false;
        }

        public IReadOnlyList<T> GetAll<T>() where T : ContentDefinition
        {
            if (_byType.TryGetValue(typeof(T), out var cached))
            {
                return (IReadOnlyList<T>)cached;
            }

            var matches = new List<T>();
            foreach (var definition in _catalog.Definitions)
            {
                if (definition is T typed)
                {
                    matches.Add(typed);
                }
            }

            var result = matches.AsReadOnly();
            _byType.Add(typeof(T), result);
            return result;
        }
    }
}
