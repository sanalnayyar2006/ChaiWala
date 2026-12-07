using System.Collections.Generic;
using ChaiWala.Gameplay.Content;
using UnityEditor;
using UnityEngine;

namespace ChaiWala.Tests.EditMode
{
    /// <summary>Creates in-memory content and catalogs; tracks them so tests can destroy them.</summary>
    public sealed class ContentTestUtility
    {
        private readonly List<Object> _created = new();

        public T Create<T>(string id) where T : ContentDefinition
        {
            var definition = ScriptableObject.CreateInstance<T>();
            definition.name = id ?? "unnamed";
            var serialized = new SerializedObject(definition);
            serialized.FindProperty("_id").stringValue = id;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            _created.Add(definition);
            return definition;
        }

        public ContentCatalog CreateCatalog(params ContentDefinition[] definitions)
        {
            var catalog = ScriptableObject.CreateInstance<ContentCatalog>();
            var serialized = new SerializedObject(catalog);
            var list = serialized.FindProperty("_definitions");
            list.arraySize = definitions.Length;
            for (var index = 0; index < definitions.Length; index++)
            {
                list.GetArrayElementAtIndex(index).objectReferenceValue = definitions[index];
            }

            serialized.ApplyModifiedPropertiesWithoutUndo();
            _created.Add(catalog);
            return catalog;
        }

        public void Track(Object created) => _created.Add(created);

        public void DestroyAll()
        {
            foreach (var created in _created)
            {
                Object.DestroyImmediate(created);
            }

            _created.Clear();
        }
    }
}
