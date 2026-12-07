using NUnit.Framework;
using UnityEngine.TestTools;

namespace ChaiWala.Tests.PlayMode
{
    /// <summary>Base for PlayMode tests that boot the app through the Bootstrap scene.</summary>
    [PrebuildSetup(typeof(PlayModeStartSceneOverride))]
    public abstract class BootstrapPlayModeTest
    {
        [TearDown]
        public void DestroyBootstrappers()
        {
            PlayModeTestUtility.DestroyBootstrappers();
        }
    }
}
