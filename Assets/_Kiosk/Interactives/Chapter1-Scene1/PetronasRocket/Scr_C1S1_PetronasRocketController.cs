using DG.Tweening;
using Microsoft.MixedReality.Toolkit.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Petronas.Kiosk.Interactives
{
    public class Scr_C1S1_PetronasRocketController : MonoBehaviour
    {
        [SerializeField] private float launchThreshold = 0.1f;
        [SerializeField] private ObjectManipulator objectManipulator;
        [SerializeField] private Collider collider;
        [SerializeField] private Transform grabbable;
        [SerializeField] private UnityEvent launchEvent;

        [Header("Exhaust Properties")]
        [SerializeField] private Transform exhaustTransform;
        [SerializeField] private float[] stageYPositions;

        [Header("Speed Up Interactable Properties")]
        [SerializeField] private Collider speedUpCollider;
        [SerializeField] private UnityEvent speedUpEvent;

        [Header("Landing Properties")]
        [SerializeField] private UnityEvent slowingEvent;
        [SerializeField] private UnityEvent landingEvent;
        [SerializeField] private UnityEvent landedEvent;

        private bool isLaunched = false;

        public void Launch()
        {
            isLaunched = true;

            Sequence sequence = DOTween.Sequence().Pause().SetAutoKill(false).SetEase(Ease.Linear);
            sequence.Append(grabbable.DOLocalMoveY(0, 5.0f));
            sequence.Play();

            objectManipulator.ForceEndManipulation();
            objectManipulator.enabled = false;
            collider.enabled = false;

            launchEvent?.Invoke();
        }

        public void ResetController()
        {
            isLaunched = false;
            objectManipulator.enabled = true;
            collider.enabled = true;
            grabbable.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            grabbable.localScale = Vector3.one;
            speedUpCollider.enabled = false;
            SetExhaustPosition(0);
        }

        public void ResetRocket()
        {
            if (isLaunched)
                return;

            Sequence sequence = DOTween.Sequence().Pause().SetAutoKill(false).SetEase(Ease.Linear);
            sequence.Append(grabbable.DOLocalMoveY(0, 1.0f));
            sequence.Play();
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

        private void Update()
        {
            if (!isLaunched)
            {
                if (grabbable.localPosition.y > launchThreshold)
                {
                    Launch();
                }
                else
                {
                    if (grabbable.localPosition.y < 0f)
                    {
                        grabbable.localPosition = new Vector3(grabbable.localPosition.x, 0f, grabbable.localPosition.z);
                    }
                }
            }
        }

        public void OnClick()
        {
            speedUpEvent?.Invoke();
            speedUpCollider.enabled = false;
        }

        public void PlayLandingSequence()
        {
            float startingY = -stageYPositions[2];
            Sequence sequence = DOTween.Sequence().Pause().SetAutoKill(false).SetEase(Ease.Linear);
            sequence.PrependInterval(2.0f);
            sequence.Append(grabbable.DOLocalMoveY(startingY + 0.2f, 5.0f));
            sequence.AppendInterval(2.0f);
            sequence.AppendCallback(() => slowingEvent.Invoke());
            sequence.Append(grabbable.DOLocalMoveY(startingY * 1.5f + 0.05f, 5.0f));
            sequence.Join(grabbable.DOScale(1.5f, 5.0f));
            sequence.AppendCallback(() => landingEvent.Invoke());
            sequence.Append(grabbable.DOLocalMoveY(startingY * 2.0f, 5.0f));
            sequence.Join(grabbable.DOScale(2.0f, 5.0f));
            sequence.AppendCallback(() => landedEvent.Invoke());
            sequence.Play();
        }

        public void PlayLandingSequence_Reworked()
        {
            float startingY = -stageYPositions[2];
            Sequence sequence = DOTween.Sequence().Pause().SetAutoKill(false).SetEase(Ease.Linear);
            sequence.PrependInterval(2.0f);
            sequence.Append(grabbable.DOLocalMoveY(startingY + 0.2f, 2.0f));
            sequence.AppendInterval(2.0f);
            sequence.AppendCallback(() => slowingEvent.Invoke());
            sequence.Append(grabbable.DOLocalMoveY(startingY * 1.5f + 0.05f, 2.0f));
            sequence.Join(grabbable.DOScale(1.5f, 2.0f));
            sequence.AppendCallback(() => landingEvent.Invoke());
            sequence.Append(grabbable.DOLocalMoveY(startingY * 2.0f, 3.0f));
            sequence.Join(grabbable.DOScale(2.0f, 3.0f));
            sequence.AppendCallback(() => landedEvent.Invoke());
            sequence.Play();
        }
    }
}
