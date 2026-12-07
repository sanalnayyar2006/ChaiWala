using System;

namespace ChaiWala.Core.Save
{
    /// <summary>Stored save text could not be read back, e.g. because the file is corrupt.</summary>
    public sealed class SaveFormatException : Exception
    {
        public SaveFormatException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
