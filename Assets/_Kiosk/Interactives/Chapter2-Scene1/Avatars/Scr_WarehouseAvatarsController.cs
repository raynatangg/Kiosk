using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Petronas.Kiosk.Interactives
{
    public class Scr_WarehouseAvatarsController : MonoBehaviour
    {
        [SerializeField] private float celebrationDuration = 10.0f;
        [SerializeField] private ParticleSystem[] confettis;
        [SerializeField] private UnityEvent[] transitions;


        private Scr_WarehouseAvatar[] avatars;

        private void Awake()
        {
            avatars = GetComponentsInChildren<Scr_WarehouseAvatar>();
        }

        public void ApplyNewTransition(int newTransitionIndex)
        {
            if (newTransitionIndex < 0 || newTransitionIndex >= transitions.Length)
                return;

            transitions[newTransitionIndex].Invoke();
        }

        public void ResetAvatarsPoses()
        {
            foreach (Scr_WarehouseAvatar avatar in avatars)
            {
                avatar.ResetPose();
            }
        }

        public void CelebrateAvatars()
        {
            StartCoroutine(CelebrateAvatarsCo());
        }

        private IEnumerator CelebrateAvatarsCo()
        {
            float currDuration = 0f;
            float waitDuration = 0f;
            int confettiIndex = 0;
            float confettiDuration = 0f;
            while (currDuration < celebrationDuration)
            {
                if (waitDuration > 0)
                {
                    waitDuration -= Time.deltaTime;
                }
                else
                {
                    for (int i = 0; i < Random.Range(2, 3); i++)
                        avatars[Random.Range(0, avatars.Length)].Jump();

                    waitDuration = Random.Range(0f, 1.5f);
                }

                if (confettiDuration > 0)
                {
                    confettiDuration -= Time.deltaTime;
                }
                else
                {
                    confettis[confettiIndex].Play();
                    confettiIndex++;
                    if (confettiIndex >= confettis.Length)
                        confettiIndex = 0;

                    confettiDuration = Random.Range(2.0f, 3.0f);
                }

                currDuration += Time.deltaTime;
                yield return null;
            }
        }
    }
}
