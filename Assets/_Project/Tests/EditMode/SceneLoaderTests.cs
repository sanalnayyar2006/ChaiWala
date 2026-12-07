using System;
using ChaiWala.Core.SceneManagement;
using NUnit.Framework;
using UnityEngine;

namespace ChaiWala.Tests.EditMode
{
    public sealed class SceneLoaderTests
    {
        private SceneLoader _loader;

        [SetUp]
        public void SetUp()
        {
            _loader = new SceneLoader();
        }

        [Test]
        public void LoadAsync_NullScene_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _loader.LoadAsync(null).GetAwaiter().GetResult());
            Assert.IsFalse(_loader.IsLoading);
        }

        [Test]
        public void LoadAsync_UnassignedScene_Throws()
        {
            var scene = ScriptableObject.CreateInstance<SceneDefinition>();
            try
            {
                Assert.Throws<ArgumentException>(() => _loader.LoadAsync(scene).GetAwaiter().GetResult());
                Assert.IsFalse(_loader.IsLoading);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(scene);
            }
        }
    }
}
