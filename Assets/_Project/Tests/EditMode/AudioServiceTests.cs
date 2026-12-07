using System;
using System.Text.RegularExpressions;
using ChaiWala.Core.Audio;
using ChaiWala.Core.Settings;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace ChaiWala.Tests.EditMode
{
    public sealed class AudioServiceTests
    {
        private sealed class FakeSettings : ISettingsService
        {
            public float MusicVolume { get; private set; } = 1f;
            public float SfxVolume { get; private set; } = 1f;
            public bool VibrationEnabled { get; private set; } = true;
            public event Action Changed;

            public int SubscriberCount => Changed?.GetInvocationList().Length ?? 0;

            public void SetMusicVolume(float volume)
            {
                MusicVolume = volume;
                Changed?.Invoke();
            }

            public void SetSfxVolume(float volume)
            {
                SfxVolume = volume;
                Changed?.Invoke();
            }

            public void SetVibrationEnabled(bool enabled)
            {
                VibrationEnabled = enabled;
                Changed?.Invoke();
            }

            public void Save()
            {
            }
        }

        private FakeSettings _settings;
        private GameObject _host;
        private AudioClip _clip;
        private AudioService _service;

        [SetUp]
        public void SetUp()
        {
            _settings = new FakeSettings();
            _host = new GameObject("Host");
            _clip = AudioClip.Create("TestClip", 4410, 1, 44100, false);
            _service = new AudioService(_settings, _host.transform);
        }

        [TearDown]
        public void TearDown()
        {
            _service.Dispose();
            UnityEngine.Object.DestroyImmediate(_host);
            UnityEngine.Object.DestroyImmediate(_clip);
        }

        [Test]
        public void Constructor_CreatesMusicAndSfxSourcesUnderHost()
        {
            var sources = _host.GetComponentsInChildren<AudioSource>();

            Assert.AreEqual(2, sources.Length);
            Assert.IsTrue(Array.TrueForAll(sources, s => !s.playOnAwake && s.spatialBlend == 0f));
            Assert.AreEqual(1, Array.FindAll(sources, s => s.loop).Length, "Exactly one (music) source should loop.");
        }

        [Test]
        public void PlayMusic_SetsClipAndScaledVolume()
        {
            _settings.SetMusicVolume(0.5f);
            var cue = CreateCue(_clip, 0.8f);

            _service.PlayMusic(cue);

            var music = MusicSource();
            Assert.AreSame(_clip, music.clip);
            Assert.AreEqual(0.4f, music.volume, 1e-4f);
            UnityEngine.Object.DestroyImmediate(cue);
        }

        [Test]
        public void SettingsChange_UpdatesVolumesLive()
        {
            var cue = CreateCue(_clip, 0.5f);
            _service.PlayMusic(cue);

            _settings.SetMusicVolume(0.2f);
            _settings.SetSfxVolume(0.3f);

            Assert.AreEqual(0.1f, MusicSource().volume, 1e-4f);
            Assert.AreEqual(0.3f, SfxSource().volume, 1e-4f);
            UnityEngine.Object.DestroyImmediate(cue);
        }

        [Test]
        public void StopMusic_ClearsClip()
        {
            var cue = CreateCue(_clip, 1f);
            _service.PlayMusic(cue);

            _service.StopMusic();

            Assert.IsNull(MusicSource().clip);
            UnityEngine.Object.DestroyImmediate(cue);
        }

        [Test]
        public void NullCue_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => _service.PlayMusic(null));
            Assert.Throws<ArgumentNullException>(() => _service.PlaySfx(null));
        }

        [Test]
        public void CueWithoutClip_LogsWarning_AndDoesNotPlay()
        {
            var cue = CreateCue(null, 1f);

            LogAssert.Expect(LogType.Warning, new Regex("has no clip"));
            _service.PlayMusic(cue);

            Assert.IsNull(MusicSource().clip);
            UnityEngine.Object.DestroyImmediate(cue);
        }

        [Test]
        public void Dispose_UnsubscribesFromSettings()
        {
            Assert.AreEqual(1, _settings.SubscriberCount);

            _service.Dispose();

            Assert.AreEqual(0, _settings.SubscriberCount);
        }

        private AudioSource MusicSource() => Array.Find(_host.GetComponentsInChildren<AudioSource>(), s => s.loop);

        private AudioSource SfxSource() => Array.Find(_host.GetComponentsInChildren<AudioSource>(), s => !s.loop);

        private static AudioCue CreateCue(AudioClip clip, float volume)
        {
            var cue = ScriptableObject.CreateInstance<AudioCue>();
            var serialized = new SerializedObject(cue);
            serialized.FindProperty("_clip").objectReferenceValue = clip;
            serialized.FindProperty("_volume").floatValue = volume;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return cue;
        }
    }
}
