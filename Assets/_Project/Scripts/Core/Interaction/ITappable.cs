namespace ChaiWala.Core.Interaction
{
    /// <summary>Implemented by a component on a GameObject (or its parent) that has a Collider2D.</summary>
    public interface ITappable
    {
        void OnTapped(in TapContext context);
    }
}
