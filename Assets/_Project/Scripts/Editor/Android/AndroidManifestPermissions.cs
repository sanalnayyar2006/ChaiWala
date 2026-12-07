using System;
using System.Xml;

namespace ChaiWala.Editor.Android
{
    /// <summary>Adds &lt;uses-permission&gt; entries to an Android manifest document.</summary>
    public static class AndroidManifestPermissions
    {
        public const string Vibrate = "android.permission.VIBRATE";

        private const string ManifestElement = "manifest";
        private const string ApplicationElement = "application";
        private const string PermissionElement = "uses-permission";
        private const string AndroidPrefix = "android";
        private const string NameAttribute = "name";
        private const string AndroidNamespace = "http://schemas.android.com/apk/res/android";

        /// <returns>True if the permission was added; false if it was already present.</returns>
        public static bool Add(XmlDocument manifest, string permission)
        {
            if (manifest == null)
            {
                throw new ArgumentNullException(nameof(manifest));
            }

            var root = manifest.DocumentElement;
            if (root == null || root.Name != ManifestElement)
            {
                throw new InvalidOperationException("Document is not an Android manifest.");
            }

            foreach (XmlElement existing in root.GetElementsByTagName(PermissionElement))
            {
                if (existing.GetAttribute(NameAttribute, AndroidNamespace) == permission)
                {
                    return false;
                }
            }

            var element = manifest.CreateElement(PermissionElement);
            var nameAttribute = manifest.CreateAttribute(AndroidPrefix, NameAttribute, AndroidNamespace);
            nameAttribute.Value = permission;
            element.Attributes.Append(nameAttribute);

            var application = root[ApplicationElement];
            if (application != null)
            {
                root.InsertBefore(element, application);
            }
            else
            {
                root.AppendChild(element);
            }

            return true;
        }
    }
}
