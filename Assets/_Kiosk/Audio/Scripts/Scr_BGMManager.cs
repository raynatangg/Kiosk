using UnityEngine;

namespace Petronas.Kiosk.Audio
{
    public class Scr_BGMManager : MonoBehaviour
    {
        [SerializeField]
        private AudioSource audioSource;
        [SerializeField] [Range(0.0f, 1.0f)]
        private float audioLerpRate = 0.05f;

        private AudioClip targetClip;
        private float targetVolume = 1.0f;

        public static Scr_BGMManager Instance;

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
        }

        public void PlayBGM(AudioClip clip)
        {
            targetClip = clip;
        }

        public void StopBGM()
        {
            PlayBGM(null);
        }

        public void SetVolume(float newVolume)
        {
            targetVolume = newVolume;
        }

        private void Update()
        {
            if (audioSource.clip == targetClip && targetClip != null)
            {
                if (!audioSource.isPlaying)
                    audioSource.Play();

                if (audioSource.volume < targetVolume)
                {
                    audioSource.volume += audioLerpRate;
                    if (audioSource.volume >= targetVolume)
                    {
                        audioSource.volume = targetVolume;
                    }
                }
                else
                {
                    if (audioSource.volume > targetVolume)
                    {
                        audioSource.volume -= audioLerpRate;
                        if (audioSource.volume < targetVolume)
                        {
                            audioSource.volume = targetVolume;
                        }
                    }
                }
            }
            else
            {
                if (audioSource.volume > 0)
                {
                    audioSource.volume -= audioLerpRate;
                }
                else
                {
                    audioSource.volume = 0;
                    audioSource.clip = targetClip;
                    
                    if (audioSource.isPlaying)
                        audioSource.Stop();
                }
            }
        }
    }
}
