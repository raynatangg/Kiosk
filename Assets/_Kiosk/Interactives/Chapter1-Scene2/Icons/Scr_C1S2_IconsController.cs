using DG.Tweening;
using System;
using UnityEngine;
using UnityEngine.Events;

namespace Petronas.Kiosk.Interactives
{
    public class Scr_C1S2_IconsController : MonoBehaviour
    {
        [SerializeField] private float appearTime = 0.5f;
        [SerializeField] private float appearInterval = 0.2f;
        [SerializeField] private UnityEvent onAppearEnd;
        [SerializeField] private float transitionTime = 2.0f;
        [SerializeField] private float transitionInterval = 0.2f;
        [SerializeField] private float transitionEndDelay;
        [SerializeField] private UnityEvent onTransitionEnd;
        [SerializeField] private IconTransition[] transitions;

        private Sequence sequence;

        public void ResetIcons()
        {
            foreach (IconTransition transition in transitions)
            {
                transition.Target.localPosition = transition.StartPos;
                transition.Target.localScale = Vector3.zero;
            }
        }

        public void Appear()
        {
            if (sequence != null)
                sequence.Kill();

            sequence = DOTween.Sequence().Pause().SetAutoKill(false).SetEase(Ease.Linear);

            for (int i = 0; i < transitions.Length; i++)
            {
                sequence.Insert(i * appearInterval, transitions[i].Target.DOScale(1.0f, appearTime));
            }

            sequence.AppendCallback(onAppearEnd.Invoke);
            sequence.Play();
        }

        public void Transition()
        {
            if (sequence != null)
                sequence.Kill();

            sequence = DOTween.Sequence().Pause().SetAutoKill(false).SetEase(Ease.Linear);

            for (int i = 0; i < transitions.Length; i++)
            {
                sequence.Insert(i * transitionInterval, transitions[i].Target.DOScale(0f, transitionTime));
                sequence.Insert(i * transitionInterval, transitions[i].Target.DOLocalMove(Vector3.zero, transitionTime));
            }

            sequence.AppendInterval(transitionEndDelay);
            sequence.AppendCallback(onTransitionEnd.Invoke);
            sequence.Play();
        }

        [Serializable]
        private struct IconTransition
        {
            public Transform Target;
            public Vector3 StartPos;
        }
    }
}
