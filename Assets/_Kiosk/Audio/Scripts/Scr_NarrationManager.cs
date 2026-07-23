using Petronas.Kiosk.Utilities;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Petronas.Kiosk.Audio
{
    [Serializable]
    public struct Narration
    {
        public AudioClip AudioClip;
        public Transform Target;
        public TMP_Text TargetTMP;
        public Subtitle[] Subtitles; // Duration of each Subtitle must be in ascending order
        public DelayedUnityEvent OnAudioStarted; // Called when Narration starts playing
        public DelayedUnityEvent OnAudioEnded; // Called when Narration gets overriden or completes
        public DelayedUnityEvent OnAudioCompleted; // Called when Narration completes
    }

    [Serializable]
    public struct Subtitle
    {
        public float Duration; // Shows Text on TargetTMP at after Duration played of the AudioClip
        public string Text;
    }

    public class Scr_NarrationManager : MonoBehaviour
    {
        [SerializeField] private AudioSource audioSource;

        private IEnumerator currentNarrationCo;
        private Narration? currentNarration;

        public static Scr_NarrationManager Instance;

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
        }

        public void PlayNarration(Narration narration)
        {
            if (narration.AudioClip == null)
                return;

            StopCurrentNarration();
            audioSource.clip = narration.AudioClip;
            currentNarration = narration;

            StartCoroutine(InvokeDelayedEventCo(narration.OnAudioStarted.Event, narration.OnAudioStarted.Delay));

            if (narration.Target == null)
            {
                audioSource.spatialBlend = 0;
            }
            else
            {
                audioSource.spatialBlend = 1;
                transform.SetPositionAndRotation(narration.Target.position, narration.Target.rotation);
            }

            currentNarrationCo = PlayNarrationCo(narration);
            StartCoroutine(currentNarrationCo);
        }

        public void StopNarration()
        {
            StopCurrentNarration();
            audioSource.clip = null;
            currentNarration = null;
        }

        private IEnumerator PlayNarrationCo(Narration narration)
        {
            audioSource.Play();
            int currSubtitle = 0;
            while (audioSource.isPlaying)
            {
                if (narration.TargetTMP != null && currSubtitle >= 0 && currSubtitle < narration.Subtitles.Length)
                {
                    if (audioSource.time >= narration.Subtitles[currSubtitle].Duration)
                    {
                        narration.TargetTMP.text = narration.Subtitles[currSubtitle].Text;
                        currSubtitle++;
                    }
                }
                yield return null;
            }
            audioSource.clip = null;
            currentNarration = null;

            if (narration.TargetTMP != null)
                narration.TargetTMP.text = string.Empty;

            StartCoroutine(InvokeDelayedEventCo(narration.OnAudioEnded.Event, narration.OnAudioEnded.Delay));
            StartCoroutine(InvokeDelayedEventCo(narration.OnAudioCompleted.Event, narration.OnAudioCompleted.Delay));
        }

        private IEnumerator InvokeDelayedEventCo(UnityEvent unityEvent, float delay)
        {
            yield return new WaitForSeconds(delay);
            unityEvent.Invoke();
        }

        private void StopCurrentNarration()
        {
            if (currentNarrationCo != null)
            {
                StopAllCoroutines();
            }

            if (currentNarration.HasValue)
            {
                StartCoroutine(InvokeDelayedEventCo(currentNarration.Value.OnAudioEnded.Event, currentNarration.Value.OnAudioEnded.Delay));
            }

            audioSource.Stop();
        }
    }
}
