using System.Collections;
using ChaiWala.App;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace ChaiWala.Tests.PlayMode
{
    public sealed class BootstrapTests : BootstrapPlayModeTest
    {
        [UnityTest]
        public IEnumerator Bootstrap_LoadsStartupScene()
        {
            var expectedScene = PlayModeTestUtility.LoadSingleAsset<AppConfig>().StartupScene.SceneName;

            yield return PlayModeTestUtility.LoadBootstrap();
            yield return PlayModeTestUtility.WaitForActiveScene(expectedScene);

            Assert.IsNotNull(Object.FindAnyObjectByType<Bootstrapper>(), "Bootstrapper should survive the scene change.");
        }
    }
}
