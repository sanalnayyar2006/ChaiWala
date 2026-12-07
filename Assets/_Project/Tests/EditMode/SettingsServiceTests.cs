using System;
using System.Collections.Generic;
using System.IO;
using ChaiWala.Core.Save;
using ChaiWala.Core.Settings;
using NUnit.Framework;
using UnityEngine;

namespace ChaiWala.Tests.EditMode
{
    public sealed class SettingsServiceTests
    {
        private sealed class FakeSaveService : ISaveService
        {
            private readonly Dictionary<SaveKey, object> _store = new();

            public int SaveCount { get; private set; }

            public void Save<T>(SaveKey key, T data) where T : class
            {
                _store[key] = data;
                SaveCount++;
            }

            public bool TryLoad<T>(SaveKey key, out T data) where T : class
            {
                data = _store.TryGetValue(key, out var value) ? value as T : null;
                return data != null;
            }

            public bool Exists(SaveKey key) => _store.ContainsKey(key);

            public void Delete(SaveKey key) => _store.Remove(key);

            public void Seed<T>(T data) where T : class => _store[new SaveKey("settings")] = data;
        }

        private FakeSaveService _saveService;
        private SettingsConfig _config;

        [SetUp]
        public void SetUp()
        {
            _saveService = new FakeSaveService();
            _config = ScriptableObject.CreateInstance<SettingsConfig>();
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_config);
        }

        [Test]
        public void NoSave_UsesConfigDefaults()
        {
            var defaults = _config.CreateDefaults();

            var service = new SettingsService(_saveService, _config);

            Assert.AreEqual(defaults.MusicVolume, service.MusicVolume);
            Assert.AreEqual(defaults.SfxVolume, service.SfxVolume);
            Assert.AreEqual(defaults.VibrationEnabled, service.VibrationEnabled);
        }

        [Test]
        public void ExistingSave_IsLoaded()
        {
            _saveService.Seed(new SettingsData { MusicVolume = 0.3f, SfxVolume = 0.6f, VibrationEnabled = false });

            var service = new SettingsService(_saveService, _config);

            Assert.AreEqual(0.3f, service.MusicVolume);
            Assert.AreEqual(0.6f, service.SfxVolume);
            Assert.IsFalse(service.VibrationEnabled);
        }

        [Test]
        public void SavedOutOfRangeValues_AreRepaired()
        {
            _saveService.Seed(new SettingsData { MusicVolume = 5f, SfxVolume = float.NaN });

            var service = new SettingsService(_saveService, _config);

            Assert.AreEqual(1f, service.MusicVolume);
            Assert.AreEqual(_config.CreateDefaults().SfxVolume, service.SfxVolume);
        }

        [Test]
        public void SetVolume_ClampsToRange()
        {
            var service = new SettingsService(_saveService, _config);

            service.SetMusicVolume(-1f);
            service.SetSfxVolume(2f);

            Assert.AreEqual(0f, service.MusicVolume);
            Assert.AreEqual(1f, service.SfxVolume);
        }

        [Test]
        public void SetVolume_NaN_Throws()
        {
            var service = new SettingsService(_saveService, _config);

            Assert.Throws<ArgumentException>(() => service.SetMusicVolume(float.NaN));
            Assert.Throws<ArgumentException>(() => service.SetSfxVolume(float.NaN));
        }

        [Test]
        public void Changed_RaisedOnlyWhenValueChanges()
        {
            var service = new SettingsService(_saveService, _config);
            var changes = 0;
            service.Changed += () => changes++;

            service.SetMusicVolume(0.5f);
            service.SetMusicVolume(0.5f);
            service.SetVibrationEnabled(!service.VibrationEnabled);
            service.SetVibrationEnabled(service.VibrationEnabled);

            Assert.AreEqual(2, changes);
        }

        [Test]
        public void Save_WritesOnlyWhenDirty()
        {
            var service = new SettingsService(_saveService, _config);

            service.Save();
            Assert.AreEqual(0, _saveService.SaveCount);

            service.SetSfxVolume(0.2f);
            service.Save();
            service.Save();
            Assert.AreEqual(1, _saveService.SaveCount);
        }

        [Test]
        public void Settings_PersistThroughRealSaveFile()
        {
            var root = Path.Combine(Path.GetTempPath(), "ChaiWalaSettingsTests_" + Guid.NewGuid().ToString("N"));
            try
            {
                var saveService = new SaveService(new FileSaveStorage(root), new JsonSaveSerializer());
                var first = new SettingsService(saveService, _config);
                first.SetMusicVolume(0.25f);
                first.SetVibrationEnabled(false);
                first.Save();

                var reloaded = new SettingsService(saveService, _config);

                Assert.AreEqual(0.25f, reloaded.MusicVolume);
                Assert.IsFalse(reloaded.VibrationEnabled);
            }
            finally
            {
                if (Directory.Exists(root))
                {
                    Directory.Delete(root, recursive: true);
                }
            }
        }
    }
}
