using System;
using System.Collections.Generic;

namespace ChaiWala.Gameplay.Content
{
    /// <summary>The content catalog failed validation; <see cref="Errors"/> lists every problem found.</summary>
    public sealed class ContentValidationException : Exception
    {
        public ContentValidationException(IReadOnlyList<string> errors)
            : base("Content catalog is invalid:\n" + string.Join("\n", errors))
        {
            Errors = errors;
        }

        public IReadOnlyList<string> Errors { get; }
    }
}
