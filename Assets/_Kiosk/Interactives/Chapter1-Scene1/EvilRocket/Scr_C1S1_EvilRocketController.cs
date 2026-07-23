using DG.Tweening;
using Petronas.Kiosk.Utilities;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Petronas.Kiosk.Interactives
{
    public class Scr_C1S1_EvilRocketController : MonoBehaviour
    {
        [SerializeField] private DelayedUnityEvent competitorEntryEvent;
        [SerializeField] private Transform grabbable;

        [Header("Exhaust Properties")]
        [SerializeField] private Transform exhaustTransform;
        [SerializeField] private float[] stageYPositions;

        public void InvokeDelayedCompetitorEntryEvent()
        {
            StartCoroutine(InvokeDelayedEventCo(competitorEntryEvent.Event, competitorEntryEvent.Delay));
        }

        public void SetExhaustPosition(int stage)
        {
            exhaustTransform.localPosition = new Vector3(0, stageYPositions[stage], 0);

            if (stage == 0)
            {
                grabbable.localPosition = new Vector3(0, -stageYPositions[stage], 0);
            }
            else
            {
                Sequence sequence = DOTween.Sequence().Pause().SetAutoKill(false).SetEase(Ease.Linear);
                sequence.Append(grabbable.DOLocalMoveY(-stageYPositions[stage], 1.0f));
                sequence.Play();
            }
        }


        private IEnumerator InvokeDelayedEventCo(UnityEvent unityEvent, float delay)
        {
            yield return new WaitForSeconds(delay);
            unityEvent.Invoke();
        }
    }
}
