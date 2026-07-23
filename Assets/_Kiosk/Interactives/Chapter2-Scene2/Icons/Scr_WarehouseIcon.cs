using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.Events;

namespace Petronas.Kiosk.Interactives
{
    public class Scr_WarehouseIcon : MonoBehaviour
    {
        [SerializeField] private Scr_AnimationEvents animationEvents;
        [SerializeField] private Pose resetPose;
        [SerializeField] private IconPose[] poses;

        public void AppearIcon()
        {
            gameObject.SetActive(true);
            transform.localPosition = resetPose.position;
            transform.localRotation = resetPose.rotation;
            transform.localScale = Vector3.zero;
            animationEvents.ResetAnimation("Appear");
            Sequence sequence = DOTween.Sequence().Pause().SetAutoKill(false).SetEase(Ease.Linear);
            sequence.Append(transform.DOScale(Vector3.one, 1.0f));
            sequence.AppendCallback(() => animationEvents.PlayAnimation("Appear"));
            sequence.Play();
        }

        public void ApplyNewPose(int newPoseIndex)
        {
            if (newPoseIndex < 0 || newPoseIndex >= poses.Length)
                return;

            Sequence sequence = DOTween.Sequence().Pause().SetAutoKill(false).SetEase(Ease.Linear);
            sequence.Append(transform.DOLocalMove(poses[newPoseIndex].Position, poses[newPoseIndex].TransitionTime));
            sequence.Join(transform.DOLocalRotate(poses[newPoseIndex].Rotation, poses[newPoseIndex].TransitionTime));
            sequence.Join(transform.DOScale(poses[newPoseIndex].Scale, poses[newPoseIndex].TransitionTime));
            sequence.AppendCallback(poses[newPoseIndex].OnPoseEnd.Invoke);
            sequence.Play();
        }

        [Serializable]
        private struct IconPose
        {
            public float TransitionTime;
            public Vector3 Position;
            public Vector3 Rotation;
            public Vector3 Scale;
            public UnityEvent OnPoseEnd;
        }
    }
}
