using System;
using System.Collections.Generic;
using ChaiWala.Gameplay.Customers;
using ChaiWala.Gameplay.Rush;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    public sealed class CustomerSpawnerTests
    {
        private RushTestContent _content;

        [SetUp]
        public void SetUp() => _content = new RushTestContent();

        [TearDown]
        public void TearDown() => _content.DestroyAll();

        [Test]
        public void FirstArrivesImmediately_ThenAfterRandomGaps_UpToLimit()
        {
            var stage = _content.Stage(1);
            var chai = _content.Recipe("chai", stage, 10, 3f);
            var office = _content.Customer("office", stage, 10f, 0, chai);
            var random = new FakeRandomSource();
            random.Floats.Enqueue(5f);
            random.Floats.Enqueue(8f);
            var spawner = new CustomerSpawner(_content.Config(customers: 3), random, new[] { office }, 1);
            var spawned = new List<Customer>();
            spawner.Spawned += spawned.Add;

            spawner.Tick(0.01f);
            Assert.AreEqual(1, spawned.Count);
            spawner.Tick(4.9f);
            Assert.AreEqual(1, spawned.Count);
            spawner.Tick(0.2f);
            Assert.AreEqual(2, spawned.Count);
            spawner.Tick(8f);
            Assert.AreEqual(3, spawned.Count);
            Assert.IsTrue(spawner.IsFinished);
            spawner.Tick(100f);
            Assert.AreEqual(3, spawned.Count);
        }

        [Test]
        public void PicksOnlyUnlockedCustomersAndOrders()
        {
            var stage1 = _content.Stage(1);
            var stage2 = _content.Stage(2);
            var cutting = _content.Recipe("cutting", stage1, 10, 3f);
            var masala = _content.Recipe("masala", stage2, 20, 3f);
            var office = _content.Customer("office", stage1, 10f, 0, masala, cutting);
            var trucker = _content.Customer("trucker", stage2, 10f, 0, masala);
            var spawner = new CustomerSpawner(_content.Config(customers: 5, minGap: 0f, maxGap: 0f), new FakeRandomSource(), new[] { trucker, office }, 1);
            var spawned = new List<Customer>();
            spawner.Spawned += spawned.Add;

            spawner.Tick(0.01f);

            Assert.AreEqual(5, spawned.Count);
            Assert.IsTrue(spawned.TrueForAll(customer => customer.Definition == office && customer.Order == cutting));
        }

        [Test]
        public void Stop_EndsArrivals()
        {
            var stage = _content.Stage(1);
            var office = _content.Customer("office", stage, 10f, 0, _content.Recipe("chai", stage, 10, 3f));
            var spawner = new CustomerSpawner(_content.Config(), new FakeRandomSource(), new[] { office }, 1);
            var count = 0;
            spawner.Spawned += _ => count++;

            spawner.Tick(0.01f);
            spawner.Stop();
            spawner.Tick(100f);

            Assert.AreEqual(1, count);
        }

        [Test]
        public void NoUnlockedCustomer_Throws()
        {
            var stage2 = _content.Stage(2);
            var trucker = _content.Customer("trucker", stage2, 10f, 0, _content.Recipe("masala", stage2, 20, 3f));

            Assert.Throws<InvalidOperationException>(() =>
                new CustomerSpawner(_content.Config(), new FakeRandomSource(), new CustomerDefinition[] { trucker }, 1));
        }
    }
}
