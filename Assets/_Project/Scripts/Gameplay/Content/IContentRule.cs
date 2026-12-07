using System.Collections.Generic;

namespace ChaiWala.Gameplay.Content
{
    /// <summary>
    /// A check that spans several content assets (e.g. stage numbering), which a single
    /// definition's <see cref="ContentDefinition.CollectErrors"/> cannot see.
    /// </summary>
    public interface IContentRule
    {
        /// <param name="definitions">Every catalog entry; entries may be null.</param>
        void Check(IReadOnlyList<ContentDefinition> definitions, ICollection<string> errors);
    }
}
