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

            stove.StartBrew(chai, chai.BrewSeconds, 1);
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
        public void Batch_KeepsLeftoverCupsUntilTaken()
        {
            var chai = _content.Recipe("chai", _content.Stage(1), 10, 3f);
            var stove = new Stove();

            stove.StartBrew(chai, 2f, 3);
            stove.Tick(2f);

            Assert.AreEqual(StoveState.Ready, stove.State);
            stove.TakeCup();
            stove.TakeCup();
            Assert.AreEqual(StoveState.Ready, stove.State);
            Assert.AreEqual(1, stove.Cups);
            stove.TakeCup();
            Assert.AreEqual(StoveState.Empty, stove.State);
        }

        [Test]
        public void BrewTime_IsFixedWhenTheBrewStarts()
        {
            var chai = _content.Recipe("chai", _content.Stage(1), 10, 3f);
            var stove = new Stove();

            stove.StartBrew(chai, 1f, 1);
            stove.Tick(1f);

            Assert.AreEqual(StoveState.Ready, stove.State, "Uses the brew time given at start, not the recipe's base time.");
        }

        [Test]
        public void Discard_EmptiesReadyCups()
        {
            var chai = _content.Recipe("chai", _content.Stage(1), 10, 3f);
            var stove = new Stove();
            stove.StartBrew(chai, 1f, 2);
            Assert.Throws<InvalidOperationException>(() => stove.Discard());
            stove.Tick(1f);

            stove.Discard();

            Assert.AreEqual(StoveState.Empty, stove.State);
            Assert.AreEqual(0, stove.Cups);
        }

        [Test]
        public void InvalidTransitions_Throw()
        {
            var chai = _content.Recipe("chai", _content.Stage(1), 10, 3f);
            var stove = new Stove();
            Assert.Throws<InvalidOperationException>(() => stove.TakeCup());
            stove.StartBrew(chai, chai.BrewSeconds, 1);
            Assert.Throws<InvalidOperationException>(() => stove.StartBrew(chai, chai.BrewSeconds, 1));
        }
    }
}
