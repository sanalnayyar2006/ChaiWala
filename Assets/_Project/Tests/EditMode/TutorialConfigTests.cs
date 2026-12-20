using System.Collections.Generic;
using ChaiWala.Gameplay.Tutorial;
using NUnit.Framework;
using UnityEditor;

namespace ChaiWala.Tests.EditMode
{
    public sealed class TutorialConfigTests
    {
        [Test]
        public void ShippedConfig_HasEveryPromptAndCard()
        {
            var guid = AssetDatabase.FindAssets("t:TutorialConfig")[0];
            var config = AssetDatabase.LoadAssetAtPath<TutorialConfig>(AssetDatabase.GUIDToAssetPath(guid));
            var errors = new List<string>();

            config.CollectErrors(errors);

            CollectionAssert.IsEmpty(errors, string.Join("\n", errors));
        }
    }
}
