using System;
using ChaiWala.App;
using NUnit.Framework;
using UnityEngine;

namespace ChaiWala.Tests.EditMode
{
    public sealed class AppRootTests
    {
        [Test]
        public void Constructor_NullConfig_Throws()
        {
            var host = new GameObject("Host");
            try
            {
                Assert.Throws<ArgumentNullException>(() => new AppRoot(null, host.transform));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(host);
            }
        }

        [Test]
        public void Constructor_NullPersistentRoot_Throws()
        {
            var config = ScriptableObject.CreateInstance<AppConfig>();
            try
            {
                Assert.Throws<ArgumentNullException>(() => new AppRoot(config, null));
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(config);
            }
        }
    }
}
