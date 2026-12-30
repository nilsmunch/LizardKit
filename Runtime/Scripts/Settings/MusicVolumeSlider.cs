using LizardKit.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace LizardKit.Settings
{
    public class MusicVolumeSlider : SliderSetting
    {
        public static float GlobalPreload()
        {
            return PlayerPrefs.GetFloat("bgm_volume", 0.5f);
        }

        public override void Preload()
        {            
            MusicManager.Instance.Volume = GlobalPreload();
        }

        private void OnEnable()
        {
            Slider ??= GetComponentInChildren<Slider>();
            if (Slider) Slider.value = PlayerPrefs.GetFloat("bgm_volume", 0.5f);
        }

        protected override float StartingValue() => PlayerPrefs.GetFloat(PlayerPrefKey(), 0.5f);
        public override string PlayerPrefKey() => "bgm_volume";

        protected override void ValueChanged(float val)
        {
            if (!MusicManager.Instance) return;
            MusicManager.Instance.Volume = val;
            PlayerPrefs.SetFloat("bgm_volume", val);
            PlayerPrefs.Save();
        }
    }
}