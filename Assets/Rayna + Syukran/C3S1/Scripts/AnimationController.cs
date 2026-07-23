using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using UnityEditor;

namespace Petronas.Kiosk.Scenes
{
    public class AnimationController : MonoBehaviour
    {
        [Header("Cube")]
        public Animator animator;
        public AnimationClip clip;
        public Scr_SceneController sceneController;

        [Header("Magnet")]
        public GameObject magnet;
        public Animator magnetAnimator;
        public AnimationClip magnetClip;

        [Header("Coin")]
        public GameObject coin;
        public Animator coinAnimator;

        [Header("Rocket")]
        public GameObject rocket;
        public Animator rocketAnimator;
        public AnimationClip rocketClip;

        [Header("Astronaut")]
        public GameObject astronaut;
        public Animator astronautAnimator;
        public AnimationClip astronautClip;

        private void Start()
        {
            if (animator == null) animator = GetComponent<Animator>();
        }

        /*
        public void PlayAnimation1()
        {
            if (animator != null && clip != null)
            {
                animator.Play(clip.name, 0, 0);
                AnimationEvent[] events = AnimationUtility.GetAnimationEvents(clip);
                foreach (var evt in events)
                {
                    animator.SetTrigger(evt.functionName);
                }
            }
        }
        */

        

        public void PlayNarration1()
        {
            sceneController.PlayNarration(1);
        }

        #region MagnetSection
        public void MagnetSceneStart()
        {
            magnet.SetActive(true);
        }

        public void MoveToMagnet()
        {
            magnetAnimator.Play(magnetClip.name);
        }
        #endregion

        #region CoinSection
        public void CoinSceneStart() { coin.SetActive(true); }

        #endregion

        #region RocketSection
        public void RocketAddOnSceneStart() 
        {
            rocket.SetActive(true);
        }

        #endregion

        #region AstronautSection
        public void AstronautSceneStart()
        {
            astronautAnimator.Play(astronautClip.name);
        }

        #endregion
    }
}


