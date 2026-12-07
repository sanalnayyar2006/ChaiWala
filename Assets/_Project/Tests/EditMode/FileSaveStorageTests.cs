using System;
using System.IO;
using ChaiWala.Core.Save;
using NUnit.Framework;

namespace ChaiWala.Tests.EditMode
{
    public sealed class FileSaveStorageTests
    {
        private static readonly SaveKey Key = new("storage_test");

        private string _root;
        private FileSaveStorage _storage;

        [SetUp]
        public void SetUp()
        {
            _root = Path.Combine(Path.GetTempPath(), "ChaiWalaSaveTests_" + Guid.NewGuid().ToString("N"));
            _storage = new FileSaveStorage(_root);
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
        public void Write_ThenRead_ReturnsContents()
        {
            _storage.Write(Key, "hello");

            Assert.IsTrue(_storage.TryReadPrimary(Key, out var contents));
            Assert.AreEqual("hello", contents);
        }

        [Test]
        public void SecondWrite_KeepsPreviousAsBackup()
        {
            _storage.Write(Key, "first");
            _storage.Write(Key, "second");

            Assert.IsTrue(_storage.TryReadPrimary(Key, out var primary));
            Assert.IsTrue(_storage.TryReadBackup(Key, out var backup));
            Assert.AreEqual("second", primary);
            Assert.AreEqual("first", backup);
        }

        [Test]
        public void Write_LeavesNoTempFile()
        {
            _storage.Write(Key, "data");

            Assert.IsEmpty(Directory.GetFiles(_root, "*.tmp"));
        }

        [Test]
        public void Read_MissingKey_ReturnsFalse()
        {
            Assert.IsFalse(_storage.TryReadPrimary(Key, out _));
            Assert.IsFalse(_storage.TryReadBackup(Key, out _));
            Assert.IsFalse(_storage.Exists(Key));
        }

        [Test]
        public void Delete_RemovesPrimaryAndBackup()
        {
            _storage.Write(Key, "first");
            _storage.Write(Key, "second");

            _storage.Delete(Key);

            Assert.IsFalse(_storage.Exists(Key));
            Assert.IsEmpty(Directory.GetFiles(_root));
        }

        [Test]
        public void UninitializedKey_Throws()
        {
            Assert.Throws<ArgumentException>(() => _storage.Write(default, "data"));
        }
    }
}
