namespace ChaiWala.Core.Interaction
{
    /// <summary>Implemented by a component on a GameObject (or its parent) that has a Collider.</summary>
    public interface ITappable
    {
        void OnTapped(in TapContext context);
    }
}
