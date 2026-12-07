namespace ChaiWala.Core.Audio
{
    public interface IAudioService
    {
        /// <summary>Loops the cue as music. Does nothing if the same cue is already playing.</summary>
        void PlayMusic(AudioCue cue);

        void StopMusic();

        /// <summary>Plays the cue once. Overlapping sound effects are allowed.</summary>
        void PlaySfx(AudioCue cue);
    }
}
