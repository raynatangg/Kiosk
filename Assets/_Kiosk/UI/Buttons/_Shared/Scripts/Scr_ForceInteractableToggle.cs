using Microsoft.MixedReality.Toolkit.UI;
using UnityEngine;

namespace Petronas.Kiosk.UI
{
    public class Scr_ForceInteractableToggle : MonoBehaviour
    {
        [SerializeField] private Interactable interactable;

        [Header("Force Initial State")]
        [SerializeField] private bool hasInitialState = false;
        [SerializeField] private bool initialToggleState = false;

        // Initialises a button's default toggle state (if any).
        private void OnEnable()
        {
            if (hasInitialState)
                ForceToggle(initialToggleState);
        }

        // Forces 'Interactable' to trigger a click event, if the toggle state desired doesn't
        // match that of 'IsToggled' from 'Interactable'
        public void ForceToggle(bool toggleState)
        {
            if (interactable.IsToggled == !toggleState)
                interactable.TriggerOnClick();
        }

        // Returns 'IsToggled' from 'Interactable'
        public bool IsToggled() { return interactable.IsToggled; }
    }
}
