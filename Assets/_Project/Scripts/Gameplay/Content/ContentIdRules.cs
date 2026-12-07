namespace ChaiWala.Gameplay.Content
{
    /// <summary>Format rules for <see cref="ContentDefinition.Id"/>.</summary>
    public static class ContentIdRules
    {
        public const int MaxLength = 64;

        public static string Description => $"1-{MaxLength} characters of a-z, 0-9 or '_'";

        public static bool IsValid(string id)
        {
            if (string.IsNullOrEmpty(id) || id.Length > MaxLength)
            {
                return false;
            }

            foreach (var character in id)
            {
                var isAllowed = character is >= 'a' and <= 'z' or >= '0' and <= '9' or '_';
                if (!isAllowed)
                {
                    return false;
                }
            }

            return true;
        }
    }
}
