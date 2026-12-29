using UnityEngine;

namespace LizardKit.Audio
{
    /// <summary>A sound that was started with <see cref="SoundEffectHandler.PlaySound"/>, to stop or change it.</summary>
    public sealed class PlayingSound
    {
        private readonly AudioSource _source;
        private readonly AudioClip _clip;
 
        internal PlayingSound(AudioSource source)
        {
            _source = source;
            _clip = source.clip;
        }
 
        // The source can be gone, or already be playing something else.
        public bool IsPlaying => _source && _source.isPlaying && _source.clip == _clip;
 
        public void SetPitch(float pitch)
        {
            if (IsPlaying) _source.pitch = pitch;
        }
 
        public void Stop()
        {
            if (!IsPlaying) return;
            _source.Stop();
            _source.loop = false;
        }
    }
}