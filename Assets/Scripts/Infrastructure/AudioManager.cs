using UnityEngine;

namespace Game.Infrastructure
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [SerializeField] private AudioSource _musicSource;
        [SerializeField] private AudioSource _sfxSource;
        [SerializeField] private AudioClip _menuMusic;
        [SerializeField] private AudioClip _snakeEscapeMusic;
        [SerializeField] private AudioClip _jumpClip;
        [SerializeField] private AudioClip _crashClip;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void PlayMenuMusic() => PlayMusic(_menuMusic);
        public void PlaySnakeEscapeMusic() => PlayMusic(_snakeEscapeMusic);
        public void PlayJump() => PlaySfx(_jumpClip);
        public void PlayCrash() => PlaySfx(_crashClip);

        private void PlayMusic(AudioClip clip)
        {
            if (clip == null || _musicSource.clip == clip) return;
            _musicSource.clip = clip;
            _musicSource.loop = true;
            _musicSource.Play();
        }

        private void PlaySfx(AudioClip clip)
        {
            if (clip != null) _sfxSource.PlayOneShot(clip);
        }
    }
}