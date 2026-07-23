using DG.Tweening;
using UnityEngine;

namespace Petronas.Kiosk.Interactives
{
    public class Scr_C1S1_CompetitorRocketController : MonoBehaviour
    {
        [SerializeField] private Transform grabbable;

        [Header("Exhaust Properties")]
        [SerializeField] private Transform exhaustTransform;
        [SerializeField] private float[] stageYPositions;

        public void SetExhaustPosition(int stage)
        {
            exhaustTransform.localPosition = new Vector3(0, stageYPositions[stage], 0);

            if (stage == 0)
            {
                grabbable.localPosition = new Vector3(0, -stageYPositions[stage], 0);
            }
            else
            {
                Sequence sequence = DOTween.Sequence().Pause().SetAutoKill(false).SetEase(Ease.Linear);
                sequence.Append(grabbable.DOLocalMoveY(-stageYPositions[stage], 1.0f));
                sequence.Play();
            }
        }
    }
}
