using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using ChaiWala.Core.Save;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace ChaiWala.Tests.EditMode
{
    public sealed class SaveServiceTests
    {
        private sealed class TestData
        {
            public int Coins { get; set; }
            public Dictionary<string, int> UpgradeLevels { get; set; } = new();
        }

        private static readonly SaveKey Key = new("service_test");

        private string _root;
        private SaveService _service;

        [SetUp]
        public void SetUp()
        {
            _root = Path.Combine(Path.GetTempPath(), "ChaiWalaSaveTests_" + Guid.NewGuid().ToString("N"));
            _service = new SaveService(new FileSaveStorage(_root), new JsonSaveSerializer());
        }

        [TearDown]
        public void TearDown()
        {
            if (Directory.Exists(_root))
            {
                Directory.Delete(_root, recursive: true);
            }
        }

        [Test]
        public void SaveThenLoad_RoundTripsData()
        {
            var saved = new TestData { Coins = 250, UpgradeLevels = { ["stove"] = 2, ["kettle"] = 1 } };

            _service.Save(Key, saved);

            Assert.IsTrue(_service.TryLoad<TestData>(Key, out var loaded));
            Assert.AreEqual(250, loaded.Coins);
            CollectionAssert.AreEquivalent(saved.UpgradeLevels, loaded.UpgradeLevels);
        }

        [Test]
        public void Save_WritesFormatVersion()
        {
            _service.Save(Key, new TestData());

            var json = File.ReadAllText(Path.Combine(_root, Key.Value + ".json"));
            StringAssert.Contains($"\"FormatVersion\":{SaveService.CurrentFormatVersion}", json);
        }

        [Test]
        public void TryLoad_MissingKey_ReturnsFalse()
        {
            Assert.IsFalse(_service.TryLoad<TestData>(Key, out var loaded));
            Assert.IsNull(loaded);
        }

        [Test]
        public void TryLoad_CorruptPrimary_FallsBackToBackup()
        {
            _service.Save(Key, new TestData { Coins = 1 });
            _service.Save(Key, new TestData { Coins = 2 });
            File.WriteAllText(Path.Combine(_root, Key.Value + ".json"), "{ not json");

            LogAssert.Expect(LogType.Warning, new Regex("Could not read"));
            LogAssert.Expect(LogType.Warning, new Regex("loaded backup"));
            Assert.IsTrue(_service.TryLoad<TestData>(Key, out var loaded));
            Assert.AreEqual(1, loaded.Coins);
        }

        [Test]
        public void TryLoad_PrimaryAndBackupCorrupt_ReturnsFalse()
        {
            _service.Save(Key, new TestData());
            _service.Save(Key, new TestData());
            File.WriteAllText(Path.Combine(_root, Key.Value + ".json"), "garbage");
            File.WriteAllText(Path.Combine(_root, Key.Value + ".json.bak"), "garbage");

            LogAssert.Expect(LogType.Warning, new Regex("Could not read"));
            LogAssert.Expect(LogType.Warning, new Regex("Could not read"));
            Assert.IsFalse(_service.TryLoad<TestData>(Key, out _));
        }

        [Test]
        public void Delete_RemovesSave()
        {
            _service.Save(Key, new TestData());

            _service.Delete(Key);

            Assert.IsFalse(_service.Exists(Key));
            Assert.IsFalse(_service.TryLoad<TestData>(Key, out _));
        }

        [Test]
        public void Save_NullData_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _service.Save<TestData>(Key, null));
        }

        [TestCase("")]
        [TestCase("Upper")]
        [TestCase("has space")]
        [TestCase("../escape")]
        public void SaveKey_InvalidValue_Throws(string value)
        {
            Assert.Throws<ArgumentException>(() => _ = new SaveKey(value));
        }
    }
}
