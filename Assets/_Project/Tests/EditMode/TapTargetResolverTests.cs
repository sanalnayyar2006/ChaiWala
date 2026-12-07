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

        private GameObject _target;
        private TapTargetResolver _resolver;

        [SetUp]
        public void SetUp()
        {
            _target = new GameObject("Tappable");
            _target.AddComponent<BoxCollider2D>().size = Vector2.one;
            _resolver = new TapTargetResolver();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_target);
        }

        [Test]
        public void PointInsideCollider_ReturnsTappable()
        {
            var tappable = _target.AddComponent<TestTappable>();
            Physics2D.SyncTransforms();

            Assert.AreSame(tappable, _resolver.Resolve(new Vector2(0.2f, -0.2f)));
        }

        [Test]
        public void TappableOnParent_IsFound()
        {
            var parent = new GameObject("Parent");
            try
            {
                var tappable = parent.AddComponent<TestTappable>();
                _target.transform.SetParent(parent.transform, false);
                Physics2D.SyncTransforms();

                Assert.AreSame(tappable, _resolver.Resolve(Vector2.zero));
            }
            finally
            {
                _target.transform.SetParent(null);
                Object.DestroyImmediate(parent);
            }
        }

        [Test]
        public void PointOutsideCollider_ReturnsNull()
        {
            _target.AddComponent<TestTappable>();
            Physics2D.SyncTransforms();

            Assert.IsNull(_resolver.Resolve(new Vector2(5f, 5f)));
        }

        [Test]
        public void ColliderWithoutTappable_ReturnsNull()
        {
            Physics2D.SyncTransforms();

            Assert.IsNull(_resolver.Resolve(Vector2.zero));
        }
    }
}
