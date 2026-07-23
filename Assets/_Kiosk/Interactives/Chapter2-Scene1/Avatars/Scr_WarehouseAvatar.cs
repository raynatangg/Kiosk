using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.Events;

namespace Petronas.Kiosk.Interactives
{
    public class Scr_WarehouseAvatar : MonoBehaviour
    {
        [SerializeField] private Scr_AnimationEvents animationEvents;
        [SerializeField] private Pose resetPose;
        [SerializeField] private AvatarPose[] poses;

        public void ApplyNewPose(int newPoseIndex)
        {
            if (newPoseIndex < 0 || newPoseIndex >= poses.Length)
                return;

            Sequence sequence = DOTween.Sequence().Pause().SetAutoKill(false).SetEase(Ease.Linear);
            sequence.PrependCallback(poses[newPoseIndex].OnPoseStart.Invoke);
            sequence.Append(transform.DOLocalMove(poses[newPoseIndex].Position, poses[newPoseIndex].TransitionTime));
            sequence.Join(transform.DOLocalRotate(poses[newPoseIndex].Rotation, poses[newPoseIndex].TransitionTime));
            sequence.AppendCallback(poses[newPoseIndex].OnPoseEnd.Invoke);
            sequence.Play();
        }

        public void ResetPose()
        {
            transform.localPosition = resetPose.position;
            transform.localRotation = resetPose.rotation;

            if (animationEvents != null)
                animationEvents.ResetAnimation("Jump");
        }

        public void Jump()
        {
            animationEvents.PlayAnimation("Jump");
        }

        [Serializable]
        private struct AvatarPose
        {
            public float TransitionTime;
            public Vector3 Position;
            public Vector3 Rotation;
            public UnityEvent OnPoseStart;
            public UnityEvent OnPoseEnd;
        }
    }
}
