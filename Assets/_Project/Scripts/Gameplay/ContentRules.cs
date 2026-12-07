using System.Collections.Generic;
using ChaiWala.Gameplay.Content;
using ChaiWala.Gameplay.Progression;

namespace ChaiWala.Gameplay
{
    /// <summary>The catalog-wide rules shipped content must pass. Used at startup and by tests.</summary>
    public static class ContentRules
    {
        public static IReadOnlyList<IContentRule> CreateDefault()
        {
            return new IContentRule[] { new StageNumberingRule() };
        }
    }
}
