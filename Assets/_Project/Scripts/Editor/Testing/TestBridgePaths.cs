using System.IO;
using UnityEngine;

namespace ChaiWala.Editor.Testing
{
    /// <summary>
    /// Files shared with <c>Tools/run-tests.sh</c>. They live under the git-ignored Logs folder,
    /// which, unlike Temp, survives batch-mode runs.
    /// </summary>
    internal static class TestBridgePaths
    {
        private const string FolderName = "TestBridge";
        private const string LogsFolderName = "Logs";
        private const string RequestFileName = "request.txt";
        private const string ResultFileName = "result.json";
        private const string TempSuffix = ".tmp";

        public static string Folder => Path.Combine(ProjectRoot, LogsFolderName, FolderName);

        /// <summary>Contains only the run id. Written by the script, deleted by the bridge.</summary>
        public static string Request => Path.Combine(Folder, RequestFileName);

        public static string Result => Path.Combine(Folder, ResultFileName);

        public static string ResultTemp => Result + TempSuffix;

        private static string ProjectRoot => Directory.GetParent(Application.dataPath).FullName;
    }
}
