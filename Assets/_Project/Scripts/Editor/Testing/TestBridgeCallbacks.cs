using System;
using UnityEditor.TestTools.TestRunner.Api;

namespace ChaiWala.Editor.Testing
{
    /// <summary>Forwards test-runner events to the bridge; ignores runs the bridge did not start.</summary>
    internal sealed class TestBridgeCallbacks : ICallbacks
    {
        private readonly Action<ITestResultAdaptor> _testFinished;
        private readonly Action<ITestResultAdaptor> _runFinished;

        public TestBridgeCallbacks(Action<ITestResultAdaptor> testFinished, Action<ITestResultAdaptor> runFinished)
        {
            _testFinished = testFinished;
            _runFinished = runFinished;
        }

        public void RunStarted(ITestAdaptor testsToRun)
        {
        }

        public void RunFinished(ITestResultAdaptor result) => _runFinished(result);

        public void TestStarted(ITestAdaptor test)
        {
        }

        public void TestFinished(ITestResultAdaptor result) => _testFinished(result);
    }
}
