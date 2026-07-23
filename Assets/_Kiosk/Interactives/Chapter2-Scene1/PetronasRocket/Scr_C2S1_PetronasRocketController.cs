using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

namespace Petronas.Kiosk.Interactives
{
    public class Scr_C2S1_PetronasRocketController : MonoBehaviour
    {
        [SerializeField] private Transform grabbable;
        [SerializeField] private Transform warehouseGroup;

        [Header("Landing Properties")]
        [SerializeField] private UnityEvent landedEvent;

        public void PlayLandingSequence()
        {
            grabbable.localPosition = new Vector3(0f, 0.2f, 0f);
            warehouseGroup.localPosition = new Vector3(0f, -0.1f, 0f);
            warehouseGroup.localScale = Vector3.zero;
            Sequence sequence = DOTween.Sequence().Pause().SetAutoKill(false).SetEase(Ease.Linear);
            sequence.Append(grabbable.DOLocalMoveY(0f, 5.0f));
            sequence.Join(warehouseGroup.DOLocalMoveY(0f, 5.0f));
            sequence.Join(warehouseGroup.DOScale(1.0f, 5.0f));
            sequence.AppendCallback(() => landedEvent.Invoke());
            sequence.Play();
        }
    }
}
