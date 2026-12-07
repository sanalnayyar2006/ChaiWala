using System.Collections.Generic;
using System.Linq;
using ChaiWala.Gameplay.Content;
using UnityEditor;
using UnityEngine;

namespace ChaiWala.Editor.Content
{
    /// <summary>Fills every <see cref="ContentCatalog"/> with all content assets in the project.</summary>
    public static class ContentCatalogBuilder
    {
        private const string MenuPath = "ChaiWala/Content/Rebuild Catalog";
        private const string DefinitionsField = "_definitions";

        [MenuItem(MenuPath)]
        public static void RebuildAll()
        {
            var definitions = FindAllDefinitions();
            foreach (var catalog in FindAssets<ContentCatalog>())
            {
                Rebuild(catalog, definitions);
                Debug.Log($"{catalog.name}: {definitions.Count} content assets.", catalog);
            }

            AssetDatabase.SaveAssets();
        }

        /// <summary>All content assets in the project, sorted by id for stable diffs.</summary>
        public static List<ContentDefinition> FindAllDefinitions()
        {
            return FindAssets<ContentDefinition>()
                .OrderBy(definition => definition.Id, System.StringComparer.Ordinal)
                .ThenBy(AssetDatabase.GetAssetPath, System.StringComparer.Ordinal)
                .ToList();
        }

        private static void Rebuild(ContentCatalog catalog, IReadOnlyList<ContentDefinition> definitions)
        {
            var serialized = new SerializedObject(catalog);
            var list = serialized.FindProperty(DefinitionsField);
            list.arraySize = definitions.Count;
            for (var index = 0; index < definitions.Count; index++)
            {
                list.GetArrayElementAtIndex(index).objectReferenceValue = definitions[index];
            }

            serialized.ApplyModifiedProperties();
        }

        private static IEnumerable<T> FindAssets<T>() where T : Object
        {
            return AssetDatabase.FindAssets($"t:{typeof(T).Name}")
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<T>)
                .Where(asset => asset != null);
        }
    }
}
