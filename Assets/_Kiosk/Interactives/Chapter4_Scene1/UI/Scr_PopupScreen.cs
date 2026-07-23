using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.Events;

namespace Petronas.Kiosk.Interactives
{
    public class Scr_PopupScreen : MonoBehaviour
    {
        [SerializeField] private Transform content;
        [SerializeField] private float transitionTime = 2.0f;
        [SerializeField] private PopupPose openPose;
        [SerializeField] private UnityEvent openEvent;
        [SerializeField] private UnityEvent openedEvent;
        [SerializeField] private PopupPose closePose;
        [SerializeField] private UnityEvent closedEvent;

        private Sequence sequence;

        public void Open()
        {
            if (sequence != null)
                sequence.Kill();

            openEvent.Invoke();

            sequence = DOTween.Sequence().Pause().SetAutoKill(false).SetEase(Ease.Linear);
            sequence.Join(content.DOLocalMove(openPose.Position, transitionTime));
            sequence.Join(content.DOLocalRotate(openPose.Rotation, transitionTime));
            sequence.Join(content.DOScale(openPose.Scale, transitionTime));
            sequence.AppendCallback(openedEvent.Invoke);
            sequence.Play();
        }

        public void Close()
        {
            if (sequence != null)
                sequence.Kill();

            content.localPosition = closePose.Position;
            content.localEulerAngles = closePose.Rotation;
            content.localScale = closePose.Scale;
            closedEvent.Invoke();
        }

        [Serializable]
        private struct PopupPose
        {
            public Vector3 Position;
            public Vector3 Rotation;
            public Vector3 Scale;
        }
    }
}
