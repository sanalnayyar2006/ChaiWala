using UnityEngine;

namespace ChaiWala.Core.SceneManagement
{
    /// <summary>
    /// Data reference to a scene, so code never refers to scenes by string.
    /// In the editor the scene asset is assigned and its name is synced automatically.
    /// </summary>
    [CreateAssetMenu(fileName = "Scene_", menuName = "ChaiWala/Core/Scene Definition")]
    public sealed class SceneDefinition : ScriptableObject
    {
#if UNITY_EDITOR
        [SerializeField] private UnityEditor.SceneAsset _sceneAsset;
#endif
        [SerializeField, HideInInspector] private string _sceneName;

        public string SceneName => _sceneName;

        public bool IsAssigned => !string.IsNullOrEmpty(_sceneName);

#if UNITY_EDITOR
        private void OnValidate()
        {
            var assetName = _sceneAsset != null ? _sceneAsset.name : string.Empty;
            if (_sceneName == assetName)
            {
                return;
            }

            _sceneName = assetName;
            UnityEditor.EditorUtility.SetDirty(this);
        }
#endif
    }
}
