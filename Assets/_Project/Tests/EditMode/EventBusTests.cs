using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using ChaiWala.Core.Events;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace ChaiWala.Tests.EditMode
{
    public sealed class EventBusTests
    {
        private struct TestEvent : IEvent
        {
            public int Value;
        }

        private struct OtherEvent : IEvent
        {
        }

        private EventBus _bus;

        [SetUp]
        public void SetUp()
        {
            _bus = new EventBus();
        }

        [Test]
        public void Publish_DeliversPayloadToSubscriber()
        {
            var received = 0;
            _bus.Subscribe<TestEvent>(e => received = e.Value);

            _bus.Publish(new TestEvent { Value = 7 });

            Assert.AreEqual(7, received);
        }

        [Test]
        public void Publish_WithoutSubscribers_DoesNothing()
        {
            Assert.DoesNotThrow(() => _bus.Publish(new TestEvent()));
        }

        [Test]
        public void Publish_OnlyReachesSubscribersOfThatEventType()
        {
            var otherCalls = 0;
            _bus.Subscribe<OtherEvent>(_ => otherCalls++);

            _bus.Publish(new TestEvent());

            Assert.AreEqual(0, otherCalls);
        }

        [Test]
        public void Dispose_StopsDelivery_AndIsIdempotent()
        {
            var calls = 0;
            var subscription = _bus.Subscribe<TestEvent>(_ => calls++);

            subscription.Dispose();
            subscription.Dispose();
            _bus.Publish(new TestEvent());

            Assert.AreEqual(0, calls);
        }

        [Test]
        public void Dispose_RemovesOnlyItsOwnSubscription()
        {
            var calls = new List<string>();
            var first = _bus.Subscribe<TestEvent>(_ => calls.Add("first"));
            _bus.Subscribe<TestEvent>(_ => calls.Add("second"));

            first.Dispose();
            _bus.Publish(new TestEvent());

            CollectionAssert.AreEqual(new[] { "second" }, calls);
        }

        [Test]
        public void UnsubscribeDuringPublish_CurrentPublishCompletes()
        {
            var calls = new List<string>();
            IDisposable second = null;
            _bus.Subscribe<TestEvent>(_ =>
            {
                calls.Add("first");
                second.Dispose();
            });
            second = _bus.Subscribe<TestEvent>(_ => calls.Add("second"));

            _bus.Publish(new TestEvent());
            _bus.Publish(new TestEvent());

            CollectionAssert.AreEqual(new[] { "first", "second", "first" }, calls);
        }

        [Test]
        public void SubscribeDuringPublish_TakesEffectNextPublish()
        {
            var lateCalls = 0;
            var subscribed = false;
            _bus.Subscribe<TestEvent>(_ =>
            {
                if (subscribed)
                {
                    return;
                }

                subscribed = true;
                _bus.Subscribe<TestEvent>(__ => lateCalls++);
            });

            _bus.Publish(new TestEvent());
            Assert.AreEqual(0, lateCalls);

            _bus.Publish(new TestEvent());
            Assert.AreEqual(1, lateCalls);
        }

        [Test]
        public void ThrowingHandler_IsLogged_AndOthersStillRun()
        {
            var secondCalled = false;
            _bus.Subscribe<TestEvent>(_ => throw new InvalidOperationException("boom"));
            _bus.Subscribe<TestEvent>(_ => secondCalled = true);

            LogAssert.Expect(LogType.Exception, new Regex("boom"));
            _bus.Publish(new TestEvent());

            Assert.IsTrue(secondCalled);
        }

        [Test]
        public void Subscribe_NullHandler_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _bus.Subscribe<TestEvent>(null));
        }
    }
}
