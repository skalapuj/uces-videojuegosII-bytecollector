using UnityEngine;

namespace ByteCollector.Audio
{
    public class AudioManager : MonoBehaviour
    {
        [Header("Canal de Eventos (Observer)")]
        [SerializeField] private AudioEventSO sfxChannel;

        [Header("Fuentes de Audio")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Música de Fondo")]
        [SerializeField] private AudioClip backgroundMusic;
        [SerializeField][Range(0f, 1f)] private float musicVolume = 0.35f;

        private void Awake()
        {
            Debug.Assert(sfxChannel != null, $"[AudioManager] Falta asignar 'sfxChannel' (AudioEventSO) en {gameObject.name}.", this);
            Debug.Assert(sfxSource != null, $"[AudioManager] Falta asignar 'sfxSource' (AudioSource) en {gameObject.name}.", this);

            if (musicSource != null && backgroundMusic != null)
            {
                musicSource.clip = backgroundMusic;
                musicSource.volume = musicVolume;
                musicSource.loop = true;
            }
        }

        private void OnEnable()
        {
            if (sfxChannel != null)
            {
                sfxChannel.OnAudioRequested += PlaySFX;
            }
        }

        private void OnDisable()
        {
            if (sfxChannel != null)
            {
                sfxChannel.OnAudioRequested -= PlaySFX;
            }
        }

        private void Start()
        {
            if (musicSource != null && backgroundMusic != null && !musicSource.isPlaying)
            {
                musicSource.Play();
            }
        }

        public void PlaySFX(AudioClip clip, float volumeScale = 1.0f)
        {
            if (sfxSource == null || clip == null) return;
            sfxSource.PlayOneShot(clip, volumeScale);
        }

        public void SetMusicVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            if (musicSource != null)
            {
                musicSource.volume = musicVolume;
            }
        }
    }
}