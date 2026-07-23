using Microsoft.MixedReality.Toolkit.UI;
using Petronas.Kiosk.Interactives;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Chapter1_4_Controller : MonoBehaviour
{
    [Header("Glow Interactables")]
    private int curTapCount = 0;
    [SerializeField] Scr_AnimationEvents scr_AnimationEvents;

    [Header("Exhaust Properties")]
    [SerializeField] private Transform exhaustTransform;
    [SerializeField] private float[] stageYPositions;

    [Header("Launch Properties")]
    [SerializeField] private float launchThreshold = 0.1f;
    [SerializeField] private ObjectManipulator objectManipulator;
    [SerializeField] private Collider collider;
    [SerializeField] private Transform grabbable;
    [SerializeField] private UnityEvent launchEvent;
    [SerializeField] private UnityEvent launchedEvent;

    private bool isLaunched = false;

    public void ResetCurrentTapCount()
    {
        curTapCount = 0;
    }

    public void OnInteractableInteracted()
    {
        curTapCount++;

        switch (curTapCount)
        {
            case 1:
                scr_AnimationEvents.PlayAnimation("Check1");
                break;

            case 2:
                scr_AnimationEvents.PlayAnimation("Check2");
                break;

            case 3:
                scr_AnimationEvents.PlayAnimation("Check3");
                break;
        }
    }

    public void Launch()
    {
        isLaunched = true;

        Sequence sequence = DOTween.Sequence().Pause().SetAutoKill(false).SetEase(Ease.Linear);
        sequence.Append(grabbable.DOLocalMove(new Vector3(0f, 0.2f * 1.25f, 0f), 3.0f));
        sequence.Join(grabbable.DOScale(Vector3.one * 1.25f, 3.0f));
        sequence.AppendCallback(launchedEvent.Invoke);
        sequence.Play();

        objectManipulator.ForceEndManipulation();
        objectManipulator.enabled = false;
        collider.enabled = false;

        launchEvent?.Invoke();
    }

    public void ResetRocket()
    {
        if (isLaunched)
            return;

        Sequence sequence = DOTween.Sequence().Pause().SetAutoKill(false).SetEase(Ease.Linear);
        sequence.Append(grabbable.DOLocalMoveY(0, 1.0f));
        sequence.Play();
    }

    public void ResetController()
    {
        isLaunched = false;
        objectManipulator.enabled = true;
        collider.enabled = true;
        grabbable.SetLocalPositionAndRotation(new Vector3(0.21f, 0f, 0f), Quaternion.identity);
        grabbable.localScale = Vector3.one * 2.0f;
        SetExhaustPosition(0);
    }

    public void SetExhaustPosition(int stage)
    {
        exhaustTransform.localPosition = new Vector3(0, stageYPositions[stage], 0);

        if (stage == 0)
        {
            grabbable.localPosition = new Vector3(0.21f, -stageYPositions[stage] * 1.25f, 0);
        }
        else
        {
            Sequence sequence = DOTween.Sequence().Pause().SetAutoKill(false).SetEase(Ease.Linear);
            sequence.Append(grabbable.DOLocalMoveY((-stageYPositions[stage] + 0.2f) * 1.25f, 1.0f));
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
}
