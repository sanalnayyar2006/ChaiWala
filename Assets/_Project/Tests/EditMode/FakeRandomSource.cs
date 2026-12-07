using System.Collections.Generic;
using ChaiWala.Core.Randomness;

namespace ChaiWala.Tests.EditMode
{
    /// <summary>Returns queued values; when empty, floats return min and ints return min.</summary>
    public sealed class FakeRandomSource : IRandomSource
    {
        public Queue<float> Floats { get; } = new();

        public Queue<int> Ints { get; } = new();

        public float Range(float minInclusive, float maxInclusive) => Floats.Count > 0 ? Floats.Dequeue() : minInclusive;

        public int Range(int minInclusive, int maxExclusive) => Ints.Count > 0 ? Ints.Dequeue() : minInclusive;
    }
}
