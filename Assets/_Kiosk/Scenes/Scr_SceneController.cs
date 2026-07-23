using Petronas.Kiosk.Audio;
using Petronas.Kiosk.Interactives;
using UnityEngine;

namespace Petronas.Kiosk.Scenes
{
    public class Scr_SceneController : MonoBehaviour
    {
        [SerializeField] private AudioClip BGMClip;
        [SerializeField] private float BGMVolume = 1.0f;
        [SerializeField] private Narration[] narrations;

        private Scr_InteractiveController[] interactiveControllers;

        private void Awake()
        {
            interactiveControllers = GetComponentsInChildren<Scr_InteractiveController>(true);
        }

        public void PlayNarration(int newNarrationIndex)
        {
            if (newNarrationIndex < 0 || newNarrationIndex >= narrations.Length)
            {
                Debug.LogError($"Narration index of {newNarrationIndex} does not exist for {gameObject.name}");
                return;
            }
            Scr_NarrationManager.Instance.PlayNarration(narrations[newNarrationIndex]);
        }

        public void StopNarration()
        {
            Scr_NarrationManager.Instance.StopNarration();
        }

        public void OnSceneStart()
        {
            if (BGMClip != null)
            {
                Scr_BGMManager.Instance.PlayBGM(BGMClip);
                Scr_BGMManager.Instance.SetVolume(BGMVolume);
            }

            foreach (Scr_InteractiveController controller in interactiveControllers)
            {
                controller.OnSceneStart();
            }
        }

        public void OnSceneEnd()
        {
            Scr_BGMManager.Instance.SetVolume(0);

            foreach (Scr_InteractiveController controller in interactiveControllers)
            {
                controller.OnSceneEnd();
            }
        }
    }
}