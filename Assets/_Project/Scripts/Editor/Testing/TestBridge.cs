using System;
using System.IO;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ChaiWala.Editor.Testing
{
    /// <summary>
    /// Lets <c>Tools/run-tests.sh</c> run the test suites inside the already-open editor, so it
    /// never has to be closed for batch mode. Watches for a request file, then refreshes assets,
    /// waits for compilation, runs EditMode then PlayMode tests and writes a JSON result.
    /// State lives in <see cref="SessionState"/> because compilation and PlayMode tests reload the domain.
    /// </summary>
    [InitializeOnLoad]
    internal static class TestBridge
    {
        private enum Phase
        {
            Idle = 0,
            Refreshing = 1,
            StartEditMode = 2,
            RunningEditMode = 3,
            StartPlayMode = 4,
            RunningPlayMode = 5,
        }

        private const double PollIntervalSeconds = 1.0;
        private const double MinRefreshSeconds = 2.0;
        private const string StatePrefix = "ChaiWala.TestBridge.";
        private const string PhaseKey = StatePrefix + "Phase";
        private const string ResultKey = StatePrefix + "Result";
        private const string RefreshStartedKey = StatePrefix + "RefreshStarted";

        private static double _nextPoll;

        static TestBridge()
        {
            if (Application.isBatchMode)
            {
                return;
            }

            TestRunnerApi.RegisterTestCallback(new TestBridgeCallbacks(OnTestFinished, OnRunFinished));
            CompilationPipeline.assemblyCompilationFinished += OnAssemblyCompiled;
            EditorApplication.update += Poll;
        }

        private static Phase CurrentPhase
        {
            get => (Phase)SessionState.GetInt(PhaseKey, (int)Phase.Idle);
            set => SessionState.SetInt(PhaseKey, (int)value);
        }

        private static void Poll()
        {
            if (EditorApplication.timeSinceStartup < _nextPoll)
            {
                return;
            }

            _nextPoll = EditorApplication.timeSinceStartup + PollIntervalSeconds;
            try
            {
                Advance();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                Reset();
            }
        }

        private static void Advance()
        {
            switch (CurrentPhase)
            {
                case Phase.Idle:
                    TryStartFromRequest();
                    break;
                case Phase.Refreshing:
                    FinishRefresh();
                    break;
                case Phase.StartEditMode:
                    Execute(TestMode.EditMode, Phase.RunningEditMode);
                    break;
                case Phase.StartPlayMode:
                    Execute(TestMode.PlayMode, Phase.RunningPlayMode);
                    break;
            }
        }

        private static void TryStartFromRequest()
        {
            if (!File.Exists(TestBridgePaths.Request))
            {
                return;
            }

            var result = new TestBridgeResult { id = File.ReadAllText(TestBridgePaths.Request).Trim() };
            File.Delete(TestBridgePaths.Request);

            var busyReason = GetBusyReason();
            if (busyReason != null)
            {
                result.status = TestBridgeResult.StatusBusy;
                result.reason = busyReason;
                WriteResult(result);
                return;
            }

            SaveResult(result);
            SessionState.SetFloat(RefreshStartedKey, (float)EditorApplication.timeSinceStartup);
            CurrentPhase = Phase.Refreshing;
            AssetDatabase.Refresh();
        }

        private static string GetBusyReason()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return "The editor is in Play Mode. Exit Play Mode and try again.";
            }

            for (var index = 0; index < SceneManager.sceneCount; index++)
            {
                if (SceneManager.GetSceneAt(index).isDirty)
                {
                    return "An open scene has unsaved changes. Save it (Cmd+S) and try again.";
                }
            }

            return null;
        }

        private static void FinishRefresh()
        {
            var waited = EditorApplication.timeSinceStartup - SessionState.GetFloat(RefreshStartedKey, 0f);
            if (waited < MinRefreshSeconds || EditorApplication.isCompiling || EditorApplication.isUpdating)
            {
                return;
            }

            var result = LoadResult();
            if (EditorUtility.scriptCompilationFailed)
            {
                result.status = TestBridgeResult.StatusCompileError;
                result.reason = "Scripts do not compile.";
                WriteResult(result);
                return;
            }

            CurrentPhase = Phase.StartEditMode;
        }

        private static void Execute(TestMode mode, Phase running)
        {
            CurrentPhase = running;
            var api = ScriptableObject.CreateInstance<TestRunnerApi>();
            api.Execute(new ExecutionSettings(new Filter { testMode = mode }));
        }

        private static void OnAssemblyCompiled(string assemblyPath, CompilerMessage[] messages)
        {
            if (CurrentPhase != Phase.Refreshing)
            {
                return;
            }

            var result = LoadResult();
            foreach (var message in messages)
            {
                if (message.type == CompilerMessageType.Error)
                {
                    result.compileErrors.Add(message.message);
                }
            }

            SaveResult(result);
        }

        private static void OnTestFinished(ITestResultAdaptor test)
        {
            if (!IsRunning() || test.HasChildren || test.TestStatus != TestStatus.Failed)
            {
                return;
            }

            var result = LoadResult();
            result.failures.Add(new TestBridgeFailure { name = test.FullName, message = test.Message });
            SaveResult(result);
        }

        private static void OnRunFinished(ITestResultAdaptor run)
        {
            if (!IsRunning())
            {
                return;
            }

            var result = LoadResult();
            var counts = CurrentPhase == Phase.RunningEditMode ? result.editMode : result.playMode;
            counts.passed = run.PassCount;
            counts.failed = run.FailCount;
            counts.skipped = run.SkipCount + run.InconclusiveCount;
            counts.total = counts.passed + counts.failed + counts.skipped;

            if (CurrentPhase == Phase.RunningEditMode)
            {
                SaveResult(result);
                CurrentPhase = Phase.StartPlayMode;
                return;
            }

            var anyFailed = result.editMode.failed > 0 || result.playMode.failed > 0;
            result.status = anyFailed ? TestBridgeResult.StatusFailed : TestBridgeResult.StatusPassed;
            WriteResult(result);
        }

        private static bool IsRunning() => CurrentPhase is Phase.RunningEditMode or Phase.RunningPlayMode;

        private static TestBridgeResult LoadResult()
        {
            var json = SessionState.GetString(ResultKey, string.Empty);
            return string.IsNullOrEmpty(json) ? new TestBridgeResult() : JsonUtility.FromJson<TestBridgeResult>(json);
        }

        private static void SaveResult(TestBridgeResult result) => SessionState.SetString(ResultKey, JsonUtility.ToJson(result));

        /// <summary>Writes the final result atomically, then returns to idle.</summary>
        private static void WriteResult(TestBridgeResult result)
        {
            Directory.CreateDirectory(TestBridgePaths.Folder);
            File.WriteAllText(TestBridgePaths.ResultTemp, JsonUtility.ToJson(result, true));
            if (File.Exists(TestBridgePaths.Result))
            {
                File.Delete(TestBridgePaths.Result);
            }

            File.Move(TestBridgePaths.ResultTemp, TestBridgePaths.Result);
            Reset();
        }

        private static void Reset()
        {
            CurrentPhase = Phase.Idle;
            SessionState.EraseString(ResultKey);
            SessionState.EraseFloat(RefreshStartedKey);
        }
    }
}
