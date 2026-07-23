using UnityEngine;

namespace Petronas.Kiosk.UI
{
    public abstract class Scr_Panel : MonoBehaviour
    {
        [SerializeField]
        protected GameObject content;

        public bool IsOpen { get => content.activeSelf; }

        public virtual void OpenPanel()
        {
            content.SetActive(true);
        }

        public virtual void ClosePanel()
        {
            content.SetActive(false);
        }

        public void TogglePanel()
        {
            if (content.activeSelf)
            {
                ClosePanel();
            }
            else
            {
                OpenPanel();
            }
        }
    }
}
