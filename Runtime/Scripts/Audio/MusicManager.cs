using System.Collections.Generic;
using LizardKit.DebugButton;
using LizardKit.Scaffolding;
using LizardKit.Settings;
using UnityEngine;

namespace LizardKit.Audio
{
    /// <summary>Plays one of the tracks at a time, and fades from one to the other when it changes.</summary>
    public class MusicManager : BaseManager<MusicManager>
    {
        // A long frame, such as while a scene loads, would otherwise swallow the fade.
        private const float LongestStep = 0.1f;

        public List<AudioClip> Tracks = new();

        [Tooltip("Plays the current track. Every fade swaps this for the source of the new track, so don't keep a copy.")]
        public AudioSource Source;

        [Tooltip("How long one track takes to fade into the next. 0 switches right away.")]
        [Min(0f)] public float FadeSeconds = 2f;

        private readonly List<Voice> _voices = new();
        private Voice _current;
        private float _volume;
        private bool _fading;
        private bool _paused;

        /// <summary>The volume of the music from 0 to 1. Can be changed during a fade.</summary>
        public float Volume
        {
            get => _volume;
            set
            {
                _volume = Mathf.Clamp01(value);
                ApplyVolume();
            }
        }

        public bool IsPlaying => Source && Source.isPlaying;

        protected override void Awake()
        {
            base.Awake();
            _volume = MusicVolumeSlider.GlobalPreload();
            // Something else may have picked a track already.
            if (_current == null) PlayNewTrack();
        }

        /// <summary>Fades to a random other track. Starts the current one over when there is no other.</summary>
        [Button]
        public void PlayNewTrack()
        {
            var candidates = Tracks.FindAll(track => track && track != Source.clip);
            if (candidates.Count > 0)
            {
                PlayTrack(candidates[UnityEngine.Random.Range(0, candidates.Count)]);
                return;
            }

            PlayTrack(Source.clip);
            if (Source.clip) Source.time = 0f;
        }

        /// <summary>Fades to this track, which doesn't have to be in the list. Also ends a pause.</summary>
        public void PlayTrack(AudioClip track)
        {
            if (!track) return;
            if (_current != null && Source.clip == track)
            {
                Resume();
                return;
            }

            // Code that sets the volume on the source itself keeps working too.
            if (_current != null && !_fading) _volume = Source.volume;
            if (_voices.Count == 0) _voices.Add(new Voice(Source));

            // A track that is still fading out turns around instead of starting over.
            var next = _voices.Find(voice => voice.Fade > 0f && voice.Source.clip == track);
            if (_paused)
            {
                // The paused track is silent already, so there is nothing to fade out.
                foreach (var voice in _voices)
                    if (voice != next) voice.Stop();
                _paused = false;
            }

            if (next != null) next.Source.UnPause();
            else
            {
                next = _voices.Find(voice => voice.Fade <= 0f) ?? AddVoice();
                next.Source.clip = track;
                next.Source.loop = true;
                next.Source.volume = 0f;
                next.Source.Play();
            }

            _current = next;
            Source = next.Source;
            _fading = true;
        }

        /// <summary>Pauses the music, together with a fade that is going on.</summary>
        public void Pause()
        {
            _paused = true;
            foreach (var voice in _voices) voice.Source.Pause();
        }

        /// <summary>Carries on where <see cref="Pause"/> left off.</summary>
        public void Resume()
        {
            _paused = false;
            foreach (var voice in _voices) voice.Source.UnPause();
            if (!Source.isPlaying) Source.Play();
        }

        private void Update()
        {
            if (!_fading || _paused) return;
            // Unscaled, so that the music also fades while the game stands still.
            var step = FadeSeconds > 0f ? Mathf.Min(Time.unscaledDeltaTime, LongestStep) / FadeSeconds : 1f;
            _fading = false;
            foreach (var voice in _voices)
            {
                var target = voice == _current ? 1f : 0f;
                voice.Fade = Mathf.MoveTowards(voice.Fade, target, step);
                if (voice.Fade != target) _fading = true;
                else if (voice != _current) voice.Stop();
            }

            ApplyVolume();
        }

        private void ApplyVolume()
        {
            // Along a sine the two tracks together stay equally loud. In a straight line the music dips halfway.
            foreach (var voice in _voices)
                voice.Source.volume = _volume * Mathf.Sin(voice.Fade * Mathf.PI / 2f);
        }

        // On its own object, because a SoundEffectHandler plays through every source on its object.
        private Voice AddVoice()
        {
            var child = new GameObject("Music Fade");
            child.transform.SetParent(Source.transform, false);
            var source = child.AddComponent<AudioSource>();
            source.playOnAwake = Source.playOnAwake;
            source.outputAudioMixerGroup = Source.outputAudioMixerGroup;
            source.mute = Source.mute;
            source.priority = Source.priority;
            source.pitch = Source.pitch;
            source.panStereo = Source.panStereo;
            source.spatialBlend = Source.spatialBlend;
            source.reverbZoneMix = Source.reverbZoneMix;
            source.bypassEffects = Source.bypassEffects;
            source.bypassListenerEffects = Source.bypassListenerEffects;
            source.bypassReverbZones = Source.bypassReverbZones;
            source.ignoreListenerPause = Source.ignoreListenerPause;
            source.ignoreListenerVolume = Source.ignoreListenerVolume;

            var voice = new Voice(source);
            _voices.Add(voice);
            return voice;
        }

        // A source, and how far it is faded in.
        private class Voice
        {
            public readonly AudioSource Source;
            public float Fade;

            public Voice(AudioSource source) => Source = source;

            public void Stop()
            {
                Fade = 0f;
                Source.Stop();
                Source.clip = null;
            }
        }
    }
}
