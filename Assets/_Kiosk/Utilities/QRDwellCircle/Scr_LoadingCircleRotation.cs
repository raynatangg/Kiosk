using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using Microsoft.MixedReality.WorldLocking.Samples.Advanced.QRSpacePins;

namespace Petronas.Kiosk.Utilities
{
    public class Scr_LoadingCircleRotation : MonoBehaviour
    {
        [SerializeField] private Image circleOutline;
        [SerializeField] private RectTransform circleOutlineRect;
        [SerializeField] private bool fillsClockwise = false;

        //[SerializeField] private bool persistsOnDisable = false;

        [SerializeField] private QRSpacePinGroup qrSpacePinGroup = null;
        [SerializeField] private Vector3 rotationOffset = new Vector3(180f, 0f, 0f);

        //[SerializeField] private AudioSource audioSource = null;
        //[SerializeField] private AudioClip audioClip = null;
        private const int UIFrom3DCoordinatesMultiplier = 10;

        private Tween circleTween;
        private void Start()
        {
            qrSpacePinGroup.OnQRCodeScanFailed += ResetTween;
            qrSpacePinGroup.OnQRCodeScanStart += StartTween;
            qrSpacePinGroup.OnQRCodeCoordinatesUpdated += UpdateLoadingCircleCoordinates;
        }

        private void UpdateLoadingCircleCoordinates(Pose loadingCirclePose, float loadingCircleSize)
        {
            if (circleOutlineRect.gameObject.activeSelf)
            {
                circleOutlineRect.localPosition = loadingCirclePose.position + (loadingCirclePose.right * 0.5f * loadingCircleSize) +
                    (loadingCirclePose.up.normalized * 0.5f * loadingCircleSize);
                circleOutlineRect.localRotation = loadingCirclePose.rotation * Quaternion.Euler(rotationOffset);
                circleOutlineRect.localScale = new Vector3(loadingCircleSize, loadingCircleSize, loadingCircleSize * 0.1f);
            }
        }

        public void StartTween(float timeForOneCycle)
        {
            KillTween();
            circleOutlineRect.gameObject.SetActive(true);

            circleOutline.fillAmount = 0;
            circleOutline.fillClockwise = fillsClockwise;

            // Animate the circle outline's fillAmount
            circleTween = circleOutline.DOFillAmount(1, timeForOneCycle).SetEase(Ease.Linear).SetLoops(1, LoopType.Yoyo)
                .OnStepComplete(() =>
                {
                    circleOutlineRect.gameObject.SetActive(false);
                    ResetTween();
                })
            .Pause();
            circleTween.Play();

            //ResetAudioSource();
            //audioSource.clip = audioClip;
            //audioSource.loop = true;
            //audioSource.Play();
        }

        private void KillTween()
        {
            if (circleTween != null)
            {
                circleTween.Kill();
                circleTween = null;
            }
        }

        //private void ResetAudioSource()
        //{
        //    audioSource.clip = null;
        //    audioSource.loop = false;
        //    audioSource.Stop();
        //}

        public void ResetTween()
        {
            if (circleTween != null)
            {
                //ResetAudioSource();
                KillTween();
                circleOutlineRect.gameObject.SetActive(false);
            }
        }

        //private void OnDisable()
        //{
        //    if (!persistsOnDisable)
        //    {
        //        ResetTween();
        //    }
        //}
    }
}
