using System.Collections.Generic;
using System.Linq;
using ChaiWala.Gameplay.Content;

namespace ChaiWala.Gameplay.Progression
{
    /// <summary>Stage numbers must be unique and run 1..N without gaps.</summary>
    public sealed class StageNumberingRule : IContentRule
    {
        public void Check(IReadOnlyList<ContentDefinition> definitions, ICollection<string> errors)
        {
            var stages = definitions.OfType<StageDefinition>().ToList();
            var expected = 1;
            foreach (var group in stages.GroupBy(stage => stage.Number).OrderBy(group => group.Key))
            {
                if (group.Count() > 1)
                {
                    errors.Add($"Stage number {group.Key} is used by: {string.Join(", ", group.Select(stage => stage.name))}.");
                }

                if (group.Key != expected)
                {
                    errors.Add($"Stage numbers must run 1, 2, 3... with no gaps; expected {expected} but found {group.Key}.");
                }

                expected = group.Key + 1;
            }
        }
    }
}
