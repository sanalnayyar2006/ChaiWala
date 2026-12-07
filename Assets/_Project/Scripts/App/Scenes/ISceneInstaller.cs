namespace ChaiWala.App.Scenes
{
    /// <summary>
    /// Implemented by a component on a scene root object. Called once after the scene loads,
    /// before any Start, to hand the scene's objects the services they need.
    /// </summary>
    public interface ISceneInstaller
    {
        void Install(AppServices services);
    }
}
