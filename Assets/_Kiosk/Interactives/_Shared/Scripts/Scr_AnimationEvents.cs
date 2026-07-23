using Petronas.Kiosk.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Petronas.Kiosk.Interactives
{
    // NOTE: Currently assuming that all 'Scr_AnimationEvents' will be tied to an Scr_InteractiveController
    [RequireComponent(typeof(Animator))]
    public class Scr_AnimationEvents : MonoBehaviour
    {
        [SerializeField] private AnimationEvent[] animationEvents;

        protected Dictionary<string, AnimationEvent> animationEventDict = new Dictionary<string, AnimationEvent>();

        protected Animator animator;

        protected void Awake()
        {
            animator = GetComponent<Animator>();
            foreach (AnimationEvent animationEvent in animationEvents)
            {
                animationEventDict.Add(animationEvent.AnimationName, animationEvent);
            }
        }

        // Call this inside AnimationClip at SECOND frame
        public void OnAnimationStart(string animationName)
        {
            if (animationEventDict.ContainsKey(animationName))
            {
                StartCoroutine(InvokeDelayedEventCo(animationEventDict[animationName].OnAnimationStart.Event, animationEventDict[animationName].OnAnimationStart.Delay));
            }
        }

        // Call this inside AnimationClip at LAST frame
        public void OnAnimationEnd(string animationName)
        {
            if (animationEventDict.ContainsKey(animationName))
            {
                StartCoroutine(InvokeDelayedEventCo(animationEventDict[animationName].OnAnimationEnd.Event, animationEventDict[animationName].OnAnimationEnd.Delay));
            }
            // NOTE: Not stopping animator component, as it will go back to the 'Empty' state, which does nothing.
            //       Stopping the animator is required ONLY IF the animation fixes some keyframes that prevents interaction.
        }

        public void PlayAnimation(string animationName)
        {
            animator.speed = 1;
            animator.Play(animationName, 0, 0);
        }

        public void ResetAnimation(string animationName)
        {
            animator.speed = 0f;
            animator.Play(animationName, 0, 0);
        }

        private IEnumerator InvokeDelayedEventCo(UnityEvent unityEvent, float delay)
        {
            yield return new WaitForSeconds(delay);
            unityEvent.Invoke();
        }

        [Serializable]
        public struct AnimationEvent
        {
            public string AnimationName;
            public DelayedUnityEvent OnAnimationStart;
            public DelayedUnityEvent OnAnimationEnd;
        }
    }
}
