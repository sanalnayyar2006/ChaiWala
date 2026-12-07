using System.Collections.Generic;

namespace ChaiWala.Gameplay.Content
{
    /// <summary>Checks a <see cref="ContentCatalog"/> for missing entries, bad ids and duplicate ids.</summary>
    public static class ContentValidator
    {
        public static IReadOnlyList<string> Validate(ContentCatalog catalog)
        {
            var errors = new List<string>();
            if (catalog == null)
            {
                errors.Add("Content catalog is not assigned.");
                return errors;
            }

            var ownersById = new Dictionary<string, string>();
            var definitions = catalog.Definitions;
            for (var index = 0; index < definitions.Count; index++)
            {
                var definition = definitions[index];
                if (definition == null)
                {
                    errors.Add($"Catalog entry {index} is empty.");
                    continue;
                }

                if (!ContentIdRules.IsValid(definition.Id))
                {
                    errors.Add($"'{definition.name}' has invalid id '{definition.Id}': use {ContentIdRules.Description}.");
                    continue;
                }

                if (ownersById.TryGetValue(definition.Id, out var owner))
                {
                    errors.Add($"Id '{definition.Id}' is used by both '{owner}' and '{definition.name}'.");
                    continue;
                }

                ownersById.Add(definition.Id, definition.name);
            }

            return errors;
        }
    }
}
