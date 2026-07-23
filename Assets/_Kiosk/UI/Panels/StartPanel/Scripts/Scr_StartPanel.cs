using Microsoft.MixedReality.WorldLocking.Samples.Advanced.QRSpacePins;
using Petronas.Kiosk.Audio;
using Petronas.Kiosk.Scenes;
using UnityEngine;

namespace Petronas.Kiosk.UI
{
    public class Scr_StartPanel : Scr_Panel
    {
        public static Scr_StartPanel Instance;

        [SerializeField] private Narration[] narrations;

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
        }

        private void Start()
        {
            OpenPanel();
        }

        public override void OpenPanel()
        {
            base.OpenPanel();
            PlayNarration(0);
            QRSpacePinGroup.Instance.Reset();
        }

        public override void ClosePanel()
        {
            base.ClosePanel();
            Scr_NarrationManager.Instance.StopNarration();
        }

        public void PlayNarration(int index)
        {
            if (index < 0 || index >= narrations.Length)
                return;

            Scr_NarrationManager.Instance.PlayNarration(narrations[index]);
        }

        public void OnNextButtonPress()
        {
            QRSpacePinGroup.OnSpacePinGroupStopped?.Invoke();
            Scr_NarrationManager.Instance.StopNarration();
            Scr_SceneManager.Instance.ChangeScene(13);
            base.ClosePanel();
        }
    }
}
