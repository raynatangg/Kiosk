using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.Events;

namespace Petronas.Kiosk.Interactives
{
    public class Scr_C1S4_PetronasRocketController : MonoBehaviour
    {
        [Header("Repair Properties")]
        [SerializeField] private float repairTime = 0.5f;
        [SerializeField] private float repairInterval = 1.0f;
        [SerializeField] private RepairPart[] parts;

        [Header("Exhaust Properties")]
        [SerializeField] private Transform exhaustTransform;
        [SerializeField] private float[] stageYPositions;

        [Header("Launch Properties")]
        [SerializeField] private Transform grabbable;
        [SerializeField] private UnityEvent launchEvent;
        [SerializeField] private UnityEvent launchedEvent;

        private Sequence sequence;

        public void Launch()
        {
            if (sequence != null)
                sequence.Kill();

            sequence = DOTween.Sequence().Pause().SetAutoKill(false).SetEase(Ease.Linear);
            sequence.Append(grabbable.DOLocalMove(new Vector3(-0.168f, 0.2f, 0f) * 0.625f, 3.0f));
            sequence.Join(grabbable.DOScale(Vector3.one * 0.625f, 3.0f));
            sequence.AppendCallback(launchedEvent.Invoke);
            sequence.Play();

            launchEvent?.Invoke();
        }

        public void ResetController()
        {
            foreach (RepairPart part in parts)
            {
                part.Cover.localScale = Vector3.zero;
                part.Smoke.SetActive(true);

            }
            grabbable.SetLocalPositionAndRotation(new Vector3(0f, 0f, 0f), Quaternion.identity);
            grabbable.localScale = Vector3.one;
            SetExhaustPosition(0);
        }

        public void SetExhaustPosition(int stage)
        {
            exhaustTransform.localPosition = new Vector3(0, stageYPositions[stage], 0);

            if (stage == 0)
            {
                grabbable.localPosition = new Vector3(0f, -stageYPositions[stage] * 0.625f, 0);
            }
            else
            {
                Sequence sequence = DOTween.Sequence().Pause().SetAutoKill(false).SetEase(Ease.Linear);
                sequence.Append(grabbable.DOLocalMoveY((-stageYPositions[stage] + 0.2f) * 0.625f, 1.0f));
                sequence.Play();
            }
        }

        public void Repair()
        {
            if (sequence != null)
                sequence.Kill();

            sequence = DOTween.Sequence().Pause().SetAutoKill(false).SetEase(Ease.Linear);

            for (int i = 0; i < parts.Length; i++)
            {
                sequence.Insert(i * repairInterval, parts[i].Cover.DOScale(1.0f, repairTime));
                int currentIndex = i;
                sequence.InsertCallback((i * repairInterval) + repairTime, () => parts[currentIndex].Smoke.SetActive(false));
                sequence.InsertCallback(i * repairInterval, parts[currentIndex].Event.Invoke);
            }

            sequence.Play();
        }

        [Serializable]
        private struct RepairPart
        {
            public GameObject Smoke;
            public Transform Cover;
            public UnityEvent Event;
        }
    }
}
