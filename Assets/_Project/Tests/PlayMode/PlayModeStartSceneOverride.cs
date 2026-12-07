using UnityEngine.TestTools;

namespace ChaiWala.Tests.PlayMode
{
    /// <summary>
    /// The editor redirects Play Mode to the Bootstrap scene. The test runner needs its own start scene,
    /// so the redirect is cleared before a PlayMode run; the editor restores it on returning to Edit Mode.
    /// Applied through <see cref="BootstrapPlayModeTest"/>.
    /// </summary>
    public sealed class PlayModeStartSceneOverride : IPrebuildSetup
    {
        public void Setup()
        {
#if UNITY_EDITOR
            UnityEditor.SceneManagement.EditorSceneManager.playModeStartScene = null;
#endif
        }
    }
}
