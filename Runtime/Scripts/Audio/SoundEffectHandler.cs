using System.Collections.Generic;
using System.Linq;
using LizardKit.DebugButton;
using LizardKit.Scaffolding;
using LizardKit.Settings;
using UnityEngine;

namespace LizardKit.Audio
{
    public class SoundEffectHandler : BaseManager<SoundEffectHandler>
    {
        public List<AudioClip> clips;
        private static List<AudioSource> _sources;
        public static float Volume;

        protected override void Awake()
        {
            base.Awake();
            Volume = SfxVolumeSlider.GlobalPreload();
            _sources = GetComponents<AudioSource>().ToList();
        }

        public static void InstallSounds(List<AudioClip> clips)
        {
            if (!Instance) return;
            foreach (var audioClip in clips)
            {
                if (!Instance.clips.Contains(audioClip)) Instance.clips.Add(audioClip);
            }
        }

        [Button]
        public void PlayTestEffect()
        {
            PlayClipLocally("Guitar");
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            _sources = null;
        }

        public void PlayClipLocally(string clipname, float jiggle = 0.1f)
        {
            var clip = clips.FirstOrDefault(a => a.name == clipname);
            var jigglePitch = 1f + (UnityEngine.Random.Range(-100, 100) * (jiggle / 100f));
            foreach (var player in _sources)
            {
                if (player.isPlaying) continue;
                player.pitch = jigglePitch;
                player.volume = Volume;
                player.clip = clip;
                player.Play();
                return;
            }
        }

        public static void PlayClip(AudioClip clip, float jiggle = 0.1f)
        {
            if (_sources == null) return;
            var jigglePitch = 1f + (UnityEngine.Random.Range(-100, 100) * (jiggle / 100f));
            foreach (var player in _sources)
            {
                if (player.isPlaying) continue;
                player.pitch = jigglePitch;
                player.clip = clip;
                player.volume = Volume;
                player.Play();
                return;
            }
        }

        public static void PlayClipWithPitch(string clipname, float pitch = 0.1f)
        {
            if (_sources == null) return;
            var clip = Instance.clips.FirstOrDefault(a => a.name == clipname);
            foreach (var player in _sources)
            {
                if (player.isPlaying) continue;
                player.pitch = pitch;
                player.clip = clip;
                player.volume = Volume;
                player.Play();
                return;
            }
        }

        public static void Play(string clipname)
        {
            if (!Instance) return;
            Instance.PlayClipLocally(clipname);
        }

        public static void PlayClean(string clipname)
        {
            if (!Instance) return;
            var clip = Instance.clips.FirstOrDefault(a => a.name == clipname);
            foreach (var player in _sources)
            {
                if (player.isPlaying) continue;
                player.clip = clip;
                player.volume = Volume;
                player.pitch = 1f;
                player.Play();
                return;
            }
        }

        /// <summary>Plays a clip, which doesn't have to be in the list.</summary>
        /// <param name="volume">On top of the volume from the settings.</param>
        /// <param name="loop">Repeats until Stop is called on the result.</param>
        /// <returns>Null when nothing plays.</returns>
        public static PlayingSound PlaySound(AudioClip clip, float volume = 1f, float pitch = 1f, bool loop = false)
        {
            if (_sources == null || !Instance || !clip) return null;
            var player = _sources.Find(source => !source.isPlaying);
            if (!player)
            {
                // All of them are busy, so add one instead of dropping the sound.
                player = Instance.gameObject.AddComponent<AudioSource>();
                player.playOnAwake = false;
                _sources.Add(player);
            }

            player.clip = clip;
            player.volume = Volume * volume;
            player.pitch = pitch;
            player.loop = loop;
            player.Play();
            return new PlayingSound(player);
        }
    }
}