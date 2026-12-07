using System;
using System.Xml;
using ChaiWala.Editor.Android;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    public sealed class AndroidManifestPermissionsTests
    {
        private const string AndroidNamespace = "http://schemas.android.com/apk/res/android";

        private const string ManifestWithApplication =
            "<?xml version=\"1.0\" encoding=\"utf-8\"?>" +
            "<manifest xmlns:android=\"" + AndroidNamespace + "\"><application /></manifest>";

        [Test]
        public void Add_InsertsPermissionBeforeApplication()
        {
            var manifest = Load(ManifestWithApplication);

            Assert.IsTrue(AndroidManifestPermissions.Add(manifest, AndroidManifestPermissions.Vibrate));

            var permission = (XmlElement)manifest.DocumentElement.FirstChild;
            Assert.AreEqual("uses-permission", permission.Name);
            Assert.AreEqual(AndroidManifestPermissions.Vibrate, permission.GetAttribute("name", AndroidNamespace));
            StringAssert.Contains("android:name=\"android.permission.VIBRATE\"", manifest.OuterXml);
        }

        [Test]
        public void Add_IsIdempotent()
        {
            var manifest = Load(ManifestWithApplication);
            AndroidManifestPermissions.Add(manifest, AndroidManifestPermissions.Vibrate);

            Assert.IsFalse(AndroidManifestPermissions.Add(manifest, AndroidManifestPermissions.Vibrate));
            Assert.AreEqual(1, manifest.GetElementsByTagName("uses-permission").Count);
        }

        [Test]
        public void Add_NonManifestDocument_Throws()
        {
            Assert.Throws<InvalidOperationException>(
                () => AndroidManifestPermissions.Add(Load("<other />"), AndroidManifestPermissions.Vibrate));
        }

        private static XmlDocument Load(string xml)
        {
            var document = new XmlDocument();
            document.LoadXml(xml);
            return document;
        }
    }
}
