using System;
using System.Linq;

namespace ChaiWala.Gameplay.Stats
{
    /// <summary>Applies several stat sources one after another (equipment, then staff).</summary>
    public sealed class CompositeStats : IStatProvider
    {
        private readonly IStatProvider[] _providers;

        public CompositeStats(params IStatProvider[] providers)
        {
            _providers = providers ?? throw new ArgumentNullException(nameof(providers));
            if (_providers.Any(provider => provider == null))
            {
                throw new ArgumentException("A stat provider is null.", nameof(providers));
            }
        }

        public float Evaluate(StatType stat, float baseValue)
        {
            return _providers.Aggregate(baseValue, (value, provider) => provider.Evaluate(stat, value));
        }
    }
}
