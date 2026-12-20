using ChaiWala.Core.Interaction;
using NUnit.Framework;
using UnityEngine;

namespace ChaiWala.Tests.EditMode
{
    public sealed class TapTargetResolverTests
    {
        private sealed class TestTappable : MonoBehaviour, ITappable
        {
            public void OnTapped(in TapContext context)
            {
            }
        }

        private static readonly Ray DownTheZAxis = new(new Vector3(0.2f, -0.2f, -10f), Vector3.forward);

        private GameObject _target;
        private TapTargetResolver _resolver;

        [SetUp]
        public void SetUp()
        {
            _target = new GameObject("Tappable");
            _target.AddComponent<BoxCollider>().size = Vector3.one;
            _resolver = new TapTargetResolver();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_target);
        }

        [Test]
        public void RayThroughCollider_ReturnsTappable_AndHitPoint()
        {
            var tappable = _target.AddComponent<TestTappable>();
            Physics.SyncTransforms();

            Assert.AreSame(tappable, _resolver.Resolve(DownTheZAxis, out var hitPoint));
            Assert.AreEqual(-0.5f, hitPoint.z, 1e-4f, "The hit is on the near face.");
        }

        [Test]
        public void TappableOnParent_IsFound()
        {
            var parent = new GameObject("Parent");
            try
            {
                var tappable = parent.AddComponent<TestTappable>();
                _target.transform.SetParent(parent.transform, false);
                Physics.SyncTransforms();

                Assert.AreSame(tappable, _resolver.Resolve(DownTheZAxis, out _));
            }
            finally
            {
                _target.transform.SetParent(null);
                Object.DestroyImmediate(parent);
            }
        }

        [Test]
        public void NearestTappable_WinsOverOneBehindIt()
        {
            var near = _target.AddComponent<TestTappable>();
            var far = new GameObject("Far");
            try
            {
                far.transform.position = new Vector3(0f, 0f, 3f);
                far.AddComponent<BoxCollider>();
                far.AddComponent<TestTappable>();
                Physics.SyncTransforms();

                Assert.AreSame(near, _resolver.Resolve(DownTheZAxis, out _));
            }
            finally
            {
                Object.DestroyImmediate(far);
            }
        }

        [Test]
        public void RayMissingEveryCollider_ReturnsNull()
        {
            _target.AddComponent<TestTappable>();
            Physics.SyncTransforms();

            Assert.IsNull(_resolver.Resolve(new Ray(new Vector3(5f, 5f, -10f), Vector3.forward), out _));
        }

        [Test]
        public void ColliderWithoutTappable_ReturnsNull()
        {
            Physics.SyncTransforms();

            Assert.IsNull(_resolver.Resolve(DownTheZAxis, out _));
        }
    }
}
