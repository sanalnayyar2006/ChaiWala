using System;
using ChaiWala.App;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    public sealed class AppRootTests
    {
        [Test]
        public void Constructor_NullConfig_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new AppRoot(null));
        }
    }
}
