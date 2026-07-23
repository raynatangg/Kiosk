using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.Events;

namespace Petronas.Kiosk.Interactives
{
    public class Scr_GalleryController : MonoBehaviour
    {
        [Header("Content Clipping Properties")]
        [SerializeField] private Transform content;
        [SerializeField] private float transitionTime = 2.0f;
        [SerializeField] private UnityEvent resetEvent;
        [SerializeField] private GalleryClipping resetClipping;
        [SerializeField] private GalleryClipping[] clippings;

        private Sequence sequence;

        public void ApplyNewClipping(int newClippingIndex)
        {
            if (newClippingIndex < 0 || newClippingIndex >= clippings.Length)
                return;

            if (sequence != null)
                sequence.Kill();

            sequence = DOTween.Sequence().Pause().SetAutoKill(false).SetEase(Ease.Linear);
            sequence.Join(content.DOLocalMove(clippings[newClippingIndex].Position, transitionTime));
            sequence.Join(content.DOLocalRotate(clippings[newClippingIndex].Rotation, transitionTime));
            sequence.Join(content.DOScale(clippings[newClippingIndex].Scale, transitionTime));
            sequence.AppendCallback(clippings[newClippingIndex].OnClippingCompleted.Invoke);
            sequence.Play();
        }

        public void ResetClipping()
        {
            content.localPosition = resetClipping.Position;
            content.localEulerAngles = resetClipping.Rotation;
            content.localScale = resetClipping.Scale;
        }

        public void ResetGallery()
        {
            resetEvent.Invoke();
        }

        [Serializable]
        private struct GalleryClipping
        {
            public Vector3 Position;
            public Vector3 Rotation;
            public Vector3 Scale;
            public UnityEvent OnClippingCompleted;
        }
    }
}
