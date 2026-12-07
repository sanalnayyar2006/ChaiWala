using System;
using ChaiWala.Core.Settings;
using UnityEngine;

namespace ChaiWala.Core.Audio
{
    /// <summary>
    /// Plays music and sound effects through two 2D audio sources created under a persistent host,
    /// applying the player's volume settings live as they change.
    /// </summary>
    public sealed class AudioService : IAudioService, IDisposable
    {
        private const string SourcesObjectName = "Audio";

        private readonly ISettingsService _settings;
        private readonly AudioSource _musicSource;
        private readonly AudioSource _sfxSource;
        private AudioCue _currentMusic;
        private bool _disposed;

        /// <param name="host">Persistent transform (survives scene loads) that owns the audio sources.</param>
        public AudioService(ISettingsService settings, Transform host)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            if (host == null)
            {
                throw new ArgumentNullException(nameof(host));
            }

            var sourcesObject = new GameObject(SourcesObjectName);
            sourcesObject.transform.SetParent(host, false);
            _musicSource = CreateSource(sourcesObject, loop: true);
            _sfxSource = CreateSource(sourcesObject, loop: false);

            ApplyVolumes();
            _settings.Changed += ApplyVolumes;
        }

        public void PlayMusic(AudioCue cue)
        {
            if (cue == null)
            {
                throw new ArgumentNullException(nameof(cue));
            }

            if (cue == _currentMusic && _musicSource.isPlaying)
            {
                return;
            }

            if (!HasClip(cue))
            {
                return;
            }

            _currentMusic = cue;
            _musicSource.clip = cue.Clip;
            ApplyVolumes();
            _musicSource.Play();
        }

        public void StopMusic()
        {
            _musicSource.Stop();
            _musicSource.clip = null;
            _currentMusic = null;
        }

        public void PlaySfx(AudioCue cue)
        {
            if (cue == null)
            {
                throw new ArgumentNullException(nameof(cue));
            }

            if (HasClip(cue))
            {
                _sfxSource.PlayOneShot(cue.Clip, cue.Volume);
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _settings.Changed -= ApplyVolumes;
            _disposed = true;
        }

        private void ApplyVolumes()
        {
            var musicCueVolume = _currentMusic != null ? _currentMusic.Volume : 1f;
            _musicSource.volume = musicCueVolume * _settings.MusicVolume;
            // One-shots scale by their cue volume on top of the source volume.
            _sfxSource.volume = _settings.SfxVolume;
        }

        private static bool HasClip(AudioCue cue)
        {
            if (cue.Clip != null)
            {
                return true;
            }

            Debug.LogWarning($"Audio cue '{cue.name}' has no clip assigned.", cue);
            return false;
        }

        private static AudioSource CreateSource(GameObject owner, bool loop)
        {
            var source = owner.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.loop = loop;
            source.spatialBlend = 0f;
            return source;
        }
    }
}
