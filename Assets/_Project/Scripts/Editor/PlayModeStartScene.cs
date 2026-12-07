using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;

namespace ChaiWala.Editor
{
    /// <summary>
    /// Entering Play Mode from any open scene starts from the first enabled build scene (Bootstrap),
    /// so services always exist. The open scenes are restored when Play Mode ends.
    /// PlayMode tests opt out through PlayModeStartSceneOverride in the test assembly.
    /// </summary>
    [InitializeOnLoad]
    internal static class PlayModeStartScene
    {
        static PlayModeStartScene()
        {
            Apply();
            EditorBuildSettings.sceneListChanged += Apply;
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            // Restores the redirect after a PlayMode test run clears it.
            if (state == PlayModeStateChange.EnteredEditMode)
            {
                Apply();
            }
        }

        private static void Apply()
        {
            var firstScene = EditorBuildSettings.scenes.FirstOrDefault(scene => scene.enabled);
            EditorSceneManager.playModeStartScene = firstScene == null
                ? null
                : AssetDatabase.LoadAssetAtPath<SceneAsset>(firstScene.path);
        }
    }
}
