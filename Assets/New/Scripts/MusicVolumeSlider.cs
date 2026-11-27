using TMPro;
using UnityEngine;
using UnityEngine.UI;
using WorldOfThePack.Audio;

namespace WorldOfThePack.NewUI
{
    public sealed class MusicVolumeSlider : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField] private Slider _slider;
        [SerializeField] private TMP_Text _label;

        private void Awake()
        {
            if (_slider == null) _slider = GetComponent<Slider>();
            if (_slider != null) _slider.onValueChanged.AddListener(OnSliderChanged);
        }

        private void OnEnable()
        {
            UpdateVisuals();
            var music = BackgroundMusicController.Instance;
            if (music != null)
            {
                music.OnVolumeChanged += OnVolumeChangedExternal;
                music.OnMusicToggled += OnMusicToggledExternal;
            }
        }

        private void OnDisable()
        {
            var music = BackgroundMusicController.Instance;
            if (music != null)
            {
                music.OnVolumeChanged -= OnVolumeChangedExternal;
                music.OnMusicToggled -= OnMusicToggledExternal;
            }
        }

        private void OnVolumeChangedExternal(float vol)
        {
            if (_slider != null && Mathf.Abs(_slider.value - vol) > 0.01f)
            {
                _slider.SetValueWithoutNotify(vol);
            }
            UpdateLabel(vol);
        }

        private void OnMusicToggledExternal(bool enabled)
        {
            UpdateVisuals();
        }

        public void OnSliderChanged(float value)
        {
            var music = BackgroundMusicController.Instance;
            if (music != null)
            {
                music.SetVolume(value);
            }
            else
            {
                PlayerPrefs.SetFloat(BackgroundMusicController.VolumePrefsKey, value);
                PlayerPrefs.Save();
            }
            UpdateLabel(value);
        }

        public void UpdateVisuals()
        {
            var music = BackgroundMusicController.Instance;
            float vol = music != null 
                ? music.Volume 
                : PlayerPrefs.GetFloat(BackgroundMusicController.VolumePrefsKey, 0.55f);

            bool enabled = music != null
                ? music.IsMusicEnabled
                : PlayerPrefs.GetInt(BackgroundMusicController.PrefsKey, 1) == 1;

            if (_slider != null)
            {
                _slider.SetValueWithoutNotify(vol);
            }

            if (!enabled)
            {
                if (_label != null)
                {
                    _label.text = "VOLUME: MUTED (MUSIC OFF)";
                    _label.color = new Color32(160, 160, 160, 220);
                }
            }
            else
            {
                UpdateLabel(vol);
            }
        }

        private void UpdateLabel(float val)
        {
            if (_label == null) return;

            if (val <= 0.001f)
            {
                _label.text = "VOLUME: MUTE [ 0% ]";
                _label.color = new Color32(230, 100, 90, 255);
            }
            else if (val >= 0.995f)
            {
                _label.text = "VOLUME: MAX [ 100% ]";
                _label.color = new Color32(255, 235, 175, 255);
            }
            else
            {
                int pct = Mathf.RoundToInt(val * 100f);
                _label.text = $"VOLUME: {pct}%";
                _label.color = new Color32(255, 235, 175, 255);
            }
        }
    }
}
