using System;
using UnityEditor;
using UnityEngine;

namespace ChaiWala.Tests.EditMode
{
    /// <summary>Sets private serialized fields in tests, the same way the Inspector does.</summary>
    public static class SerializedTestUtility
    {
        public static void Set(UnityEngine.Object target, string propertyPath, Action<SerializedProperty> assign)
        {
            var serialized = new SerializedObject(target);
            var property = serialized.FindProperty(propertyPath)
                ?? throw new ArgumentException($"No serialized property '{propertyPath}' on {target.GetType().Name}.");
            assign(property);
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void SetFlavour(UnityEngine.Object target, string propertyPath, float sweetness, float spice, float milk)
        {
            Set(target, propertyPath + "._sweetness", p => p.floatValue = sweetness);
            Set(target, propertyPath + "._spice", p => p.floatValue = spice);
            Set(target, propertyPath + "._milk", p => p.floatValue = milk);
        }
    }
}
