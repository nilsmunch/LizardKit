using System.Collections.Generic;
using LizardKit.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace LizardKit.Settings
{
    public class SfxVolumeSlider : SliderSetting
    {
        public List<AudioClip> TestEffects;
        public static float GlobalPreload()
        {
            return PlayerPrefs.GetFloat("sfx_volume", 0.75f);
        }

        protected override float StartingValue() => PlayerPrefs.GetFloat(PlayerPrefKey(), 0.75f);
        public override string PlayerPrefKey() => "sfx_volume";


        protected override void ValueChanged(float val)
        {
            SoundEffectHandler.Volume = val;
            var test = TestEffects[UnityEngine.Random.Range(0,TestEffects.Count)];
            SoundEffectHandler.PlayClip(test);
            PlayerPrefs.SetFloat(PlayerPrefKey(), val);
            PlayerPrefs.Save();
        }
    }
}