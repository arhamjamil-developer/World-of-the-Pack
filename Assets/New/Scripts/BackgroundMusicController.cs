using UnityEngine;

namespace WorldOfThePack.Audio
{
    public sealed class BackgroundMusicController : MonoBehaviour
    {
        public static BackgroundMusicController Instance { get; private set; }

        [Header("Audio Settings")]
        [SerializeField] private AudioClip _musicClip;
        [SerializeField] private AudioSource _audioSource;
        [SerializeField, Range(0f, 1f)] private float _volume = 0.55f;

        public const string PrefsKey = "MusicEnabled";
        public const string VolumePrefsKey = "MusicVolume";
        public bool IsMusicEnabled { get; private set; } = true;
        public float Volume { get; private set; } = 0.55f;

        public event System.Action<bool> OnMusicToggled;
        public event System.Action<float> OnVolumeChanged;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                transform.SetParent(null);
                DontDestroyOnLoad(gameObject);
            }
            else if (Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            if (_audioSource == null)
            {
                _audioSource = GetComponent<AudioSource>();
                if (_audioSource == null) _audioSource = gameObject.AddComponent<AudioSource>();
            }

            if (_musicClip == null)
            {
                _musicClip = Resources.Load<AudioClip>("Music_Peaceful_Violin_Loop");
            }

            Volume = PlayerPrefs.GetFloat(VolumePrefsKey, _volume);
            IsMusicEnabled = PlayerPrefs.GetInt(PrefsKey, 1) == 1;

            _audioSource.clip = _musicClip;
            _audioSource.loop = true;
            _audioSource.playOnAwake = true;
            _audioSource.spatialBlend = 0f;
            _audioSource.volume = Volume;
            _audioSource.mute = !IsMusicEnabled || Volume <= 0.001f;
            _audioSource.ignoreListenerPause = true; // Music continues playing softly when game is paused

            if (IsMusicEnabled && Volume > 0.001f && _audioSource.clip != null && !_audioSource.isPlaying)
            {
                _audioSource.Play();
            }
        }

        private void Start()
        {
            if (IsMusicEnabled && Volume > 0.001f && _audioSource != null && _audioSource.clip != null)
            {
                _audioSource.Play();
            }
        }

        public void SetVolume(float volume)
        {
            Volume = Mathf.Clamp01(volume);
            PlayerPrefs.SetFloat(VolumePrefsKey, Volume);
            PlayerPrefs.Save();

            if (_audioSource != null)
            {
                _audioSource.volume = Volume;
                if (Volume <= 0.001f)
                {
                    _audioSource.mute = true;
                }
                else if (IsMusicEnabled)
                {
                    _audioSource.mute = false;
                    if (!_audioSource.isPlaying) _audioSource.Play();
                }
            }

            OnVolumeChanged?.Invoke(Volume);
        }

        public void SetMusicEnabled(bool enabled)
        {
            IsMusicEnabled = enabled;
            PlayerPrefs.SetInt(PrefsKey, enabled ? 1 : 0);
            PlayerPrefs.Save();

            if (_audioSource != null)
            {
                if (enabled && Volume > 0.001f)
                {
                    _audioSource.mute = false;
                    if (!_audioSource.isPlaying) _audioSource.Play();
                }
                else
                {
                    _audioSource.mute = true;
                }
            }

            OnMusicToggled?.Invoke(enabled);
        }

        public void ToggleMusic()
        {
            SetMusicEnabled(!IsMusicEnabled);
        }
    }
}
