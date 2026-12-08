using System.Collections.Generic;
using System.Linq;
using ChaiWala.Gameplay.Content;

namespace ChaiWala.Tests.EditMode
{
    /// <summary>Content lookup over a fixed list, without catalog validation.</summary>
    public sealed class FakeContentDatabase : IContentDatabase
    {
        private readonly List<ContentDefinition> _definitions;

        public FakeContentDatabase(params ContentDefinition[] definitions)
        {
            _definitions = definitions.ToList();
        }

        public bool TryGet<T>(string id, out T definition) where T : ContentDefinition
        {
            definition = _definitions.OfType<T>().FirstOrDefault(candidate => candidate.Id == id);
            return definition != null;
        }

        public IReadOnlyList<T> GetAll<T>() where T : ContentDefinition => _definitions.OfType<T>().ToList();
    }
}
