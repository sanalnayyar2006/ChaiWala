using System;
using ChaiWala.Gameplay.Rush;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    public sealed class KettleTests
    {
        private RushTestContent _content;
        private FixedBrewRules _rules;
        private Kettle _kettle;

        [SetUp]
        public void SetUp()
        {
            _content = new RushTestContent();
            _rules = new FixedBrewRules { KettleCapacity = 2 };
            _kettle = new Kettle(_rules);
        }

        [TearDown]
        public void TearDown() => _content.DestroyAll();

        [Test]
        public void Pour_StoresCupsOfOneRecipe_UpToCapacity()
        {
            var chai = _content.Recipe("chai", _content.Stage(1), 10, 3f);
            var masala = _content.Recipe("masala", _content.Stage(1), 15, 3f);

            _kettle.Pour(chai);
            Assert.IsFalse(_kettle.CanPour(masala));
            _kettle.Pour(chai);

            Assert.AreEqual(2, _kettle.Cups);
            Assert.IsFalse(_kettle.CanPour(chai));
            Assert.Throws<InvalidOperationException>(() => _kettle.Pour(chai));
        }

        [Test]
        public void Capacity_FollowsRulesLive()
        {
            var chai = _content.Recipe("chai", _content.Stage(1), 10, 3f);
            _kettle.Pour(chai);
            _kettle.Pour(chai);

            _rules.KettleCapacity = 3;

            Assert.AreEqual(3, _kettle.Capacity);
            Assert.IsTrue(_kettle.CanPour(chai));
        }

        [Test]
        public void TakeLastCup_ClearsRecipe()
        {
            var chai = _content.Recipe("chai", _content.Stage(1), 10, 3f);
            _kettle.Pour(chai);

            Assert.IsTrue(_kettle.HasCupOf(chai));
            _kettle.TakeCup();

            Assert.IsTrue(_kettle.IsEmpty);
            Assert.IsNull(_kettle.Recipe);
            Assert.Throws<InvalidOperationException>(() => _kettle.TakeCup());
        }

        [Test]
        public void Empty_ThrowsAwayEveryCup()
        {
            var chai = _content.Recipe("chai", _content.Stage(1), 10, 3f);
            _kettle.Pour(chai);
            _kettle.Pour(chai);
            var changes = 0;
            _kettle.Changed += () => changes++;

            _kettle.Empty();

            Assert.IsTrue(_kettle.IsEmpty);
            Assert.IsTrue(_kettle.CanPour(_content.Recipe("masala", _content.Stage(1), 15, 3f)));
            Assert.AreEqual(1, changes);
        }

        [Test]
        public void Restore_CapsAtCapacity_AndIgnoresMissingRecipe()
        {
            var chai = _content.Recipe("chai", _content.Stage(1), 10, 3f);

            _kettle.Restore(chai, 9);
            Assert.AreEqual(2, _kettle.Cups);

            _kettle.Restore(null, 2);
            Assert.IsTrue(_kettle.IsEmpty);
        }
    }
}
