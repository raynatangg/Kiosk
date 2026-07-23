using DG.Tweening;
using System;
using UnityEngine;

namespace Petronas.Kiosk.Interactives
{
    [RequireComponent(typeof(ParticleSystem))]
    public class Scr_TrailTransition : MonoBehaviour
    {
        [SerializeField] private TrailTarget[] targets;

        private ParticleSystem particleSystem;
        private Sequence sequence;

        private void Awake()
        {
            particleSystem = GetComponent<ParticleSystem>();
        }

        public void ResetTrail()
        {
            particleSystem.Stop();
        }

        public void ApplyNewTarget(int newTargetIndex)
        {
            if (newTargetIndex < 0 || newTargetIndex >= targets.Length)
                return;

            if (sequence != null)
                sequence.Kill();

            if (targets[newTargetIndex].TransitionTime > 0f)
            {
                sequence = DOTween.Sequence().Pause().SetAutoKill(false).SetEase(Ease.Linear);
                sequence.Append(transform.DOMove(targets[newTargetIndex].Target.position + new Vector3(0f, targets[newTargetIndex].YOffset, 0f), targets[newTargetIndex].TransitionTime));
                sequence.Play();
            }
            else
            {
                transform.position = targets[newTargetIndex].Target.position + new Vector3(0f, targets[newTargetIndex].YOffset, 0f);
            }

            if (!particleSystem.isPlaying)
                particleSystem.Play();
        }

        [Serializable]
        private struct TrailTarget
        {
            public float TransitionTime;
            public Transform Target;
            public float YOffset;
        }
    }
}
