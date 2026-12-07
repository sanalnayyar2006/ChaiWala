using ChaiWala.Core.Interaction;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace ChaiWala.Tests.EditMode
{
    public sealed class TapDetectorTests
    {
        private const float MaxDuration = 0.3f;
        private const float MaxMovementFraction = 0.02f;
        private const float ScreenHeight = 1000f; // => 20 px movement allowed

        private TapConfig _config;
        private TapDetector _detector;

        [SetUp]
        public void SetUp()
        {
            _config = ScriptableObject.CreateInstance<TapConfig>();
            var serialized = new SerializedObject(_config);
            serialized.FindProperty("_maxTapDuration").floatValue = MaxDuration;
            serialized.FindProperty("_maxTapMovement").floatValue = MaxMovementFraction;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            _detector = new TapDetector(_config);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void QuickStillPress_IsTap()
        {
            _detector.Press(new Vector2(100, 100), 1f);

            Assert.IsTrue(_detector.Release(new Vector2(105, 103), 1.1f, ScreenHeight));
        }

        [Test]
        public void LongPress_IsNotTap()
        {
            _detector.Press(Vector2.zero, 1f);

            Assert.IsFalse(_detector.Release(Vector2.zero, 1f + MaxDuration + 0.01f, ScreenHeight));
        }

        [Test]
        public void Drag_IsNotTap()
        {
            _detector.Press(Vector2.zero, 1f);

            Assert.IsFalse(_detector.Release(new Vector2(0, 25), 1.1f, ScreenHeight));
        }

        [Test]
        public void MovementLimit_ScalesWithScreenHeight()
        {
            _detector.Press(Vector2.zero, 1f);

            Assert.IsTrue(_detector.Release(new Vector2(0, 35), 1.1f, ScreenHeight * 2f));
        }

        [Test]
        public void ReleaseWithoutPress_IsNotTap()
        {
            Assert.IsFalse(_detector.Release(Vector2.zero, 1f, ScreenHeight));
        }

        [Test]
        public void CancelledPress_IsNotTap()
        {
            _detector.Press(Vector2.zero, 1f);
            _detector.Cancel();

            Assert.IsFalse(_detector.Release(Vector2.zero, 1.05f, ScreenHeight));
        }

        [Test]
        public void Release_EndsTracking()
        {
            _detector.Press(Vector2.zero, 1f);
            _detector.Release(Vector2.zero, 1.05f, ScreenHeight);

            Assert.IsFalse(_detector.IsTracking);
            Assert.IsFalse(_detector.Release(Vector2.zero, 1.06f, ScreenHeight));
        }
    }
}
