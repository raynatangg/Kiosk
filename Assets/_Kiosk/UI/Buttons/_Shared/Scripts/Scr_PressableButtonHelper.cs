using UnityEngine;
using UnityEngine.Events;

namespace Petronas.Kiosk.UI
{
    public class Scr_PressableButtonHelper : MonoBehaviour
    {
        [SerializeField]
        private UnityEvent OnButtonPressed;
        [SerializeField]
        private UnityEvent OnButtonReleased;

        public void ButtonPressed()
        {
            OnButtonPressed?.Invoke();
        }

        public void ButtonReleased()
        {
            OnButtonReleased?.Invoke();
        }
    }
}