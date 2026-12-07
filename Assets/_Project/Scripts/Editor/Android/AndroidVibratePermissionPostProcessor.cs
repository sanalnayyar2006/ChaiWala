using System.IO;
using System.Xml;
using UnityEditor.Android;

namespace ChaiWala.Editor.Android
{
    /// <summary>
    /// AndroidHapticsDriver calls the platform Vibrator directly, so Unity does not add the
    /// VIBRATE permission on its own. This adds it to the generated unityLibrary manifest.
    /// </summary>
    internal sealed class AndroidVibratePermissionPostProcessor : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder => 0;

        public void OnPostGenerateGradleAndroidProject(string unityLibraryPath)
        {
            var manifestPath = Path.Combine(unityLibraryPath, "src", "main", "AndroidManifest.xml");
            var manifest = new XmlDocument();
            manifest.Load(manifestPath);

            if (AndroidManifestPermissions.Add(manifest, AndroidManifestPermissions.Vibrate))
            {
                manifest.Save(manifestPath);
            }
        }
    }
}
