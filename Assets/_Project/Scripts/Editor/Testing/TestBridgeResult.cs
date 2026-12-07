using System;
using System.Collections.Generic;

namespace ChaiWala.Editor.Testing
{
    /// <summary>Outcome of one bridge run, written as JSON for <c>Tools/run-tests.sh</c>.</summary>
    [Serializable]
    internal sealed class TestBridgeResult
    {
        public const string StatusPassed = "passed";
        public const string StatusFailed = "failed";
        public const string StatusCompileError = "compile-error";
        public const string StatusBusy = "busy";

        public string id;
        public string status;
        public string reason;
        public TestBridgeCounts editMode = new();
        public TestBridgeCounts playMode = new();
        public List<TestBridgeFailure> failures = new();
        public List<string> compileErrors = new();
    }

    [Serializable]
    internal sealed class TestBridgeCounts
    {
        public int total;
        public int passed;
        public int failed;
        public int skipped;
    }

    [Serializable]
    internal sealed class TestBridgeFailure
    {
        public string name;
        public string message;
    }
}
