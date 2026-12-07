namespace ChaiWala.Core.Save
{
    public interface ISaveSerializer
    {
        string Serialize<T>(T value);

        /// <exception cref="SaveFormatException">The text is not a valid representation of <typeparamref name="T"/>.</exception>
        T Deserialize<T>(string text);
    }
}
