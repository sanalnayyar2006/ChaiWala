using System;
using System.Text.RegularExpressions;

namespace ChaiWala.Core.Save
{
    /// <summary>
    /// Identifies one save slot. Owning systems declare their key as a static readonly field.
    /// Restricted to lowercase letters, digits, '_' and '-' so it is always a safe file name.
    /// </summary>
    public readonly struct SaveKey : IEquatable<SaveKey>
    {
        private const int MaxLength = 64;
        private static readonly Regex ValidPattern = new($"^[a-z0-9_-]{{1,{MaxLength}}}$");

        public SaveKey(string value)
        {
            if (value == null || !ValidPattern.IsMatch(value))
            {
                throw new ArgumentException(
                    $"Save key '{value}' must be 1-{MaxLength} characters of a-z, 0-9, '_' or '-'.", nameof(value));
            }

            Value = value;
        }

        public string Value { get; }

        public bool IsValid => Value != null;

        public bool Equals(SaveKey other) => Value == other.Value;

        public override bool Equals(object obj) => obj is SaveKey other && Equals(other);

        public override int GetHashCode() => Value?.GetHashCode() ?? 0;

        public override string ToString() => Value ?? string.Empty;
    }
}
