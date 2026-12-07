using System;
using ChaiWala.Gameplay.Rush;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    public sealed class StoveTests
    {
        private RushTestContent _content;

        [SetUp]
        public void SetUp() => _content = new RushTestContent();

        [TearDown]
        public void TearDown() => _content.DestroyAll();

        [Test]
        public void Brews_ForRecipeTime_ThenReady()
        {
            var chai = _content.Recipe("chai", _content.Stage(1), 10, 3f);
            var stove = new Stove();
            var finished = 0;
            stove.BrewFinished += _ => finished++;

            stove.StartBrew(chai);
            stove.Tick(1.5f);
            Assert.AreEqual(StoveState.Brewing, stove.State);
            Assert.AreEqual(0.5f, stove.Progress, 1e-4f);
            stove.Tick(1.5f);

            Assert.AreEqual(StoveState.Ready, stove.State);
            Assert.AreEqual(1, finished);
            Assert.AreSame(chai, stove.TakeCup());
            Assert.AreEqual(StoveState.Empty, stove.State);
        }

        [Test]
        public void InvalidTransitions_Throw()
        {
            var chai = _content.Recipe("chai", _content.Stage(1), 10, 3f);
            var stove = new Stove();
            Assert.Throws<InvalidOperationException>(() => stove.TakeCup());
            stove.StartBrew(chai);
            Assert.Throws<InvalidOperationException>(() => stove.StartBrew(chai));
        }
    }
}
