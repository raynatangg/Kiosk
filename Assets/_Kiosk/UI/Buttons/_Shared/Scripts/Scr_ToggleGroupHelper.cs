using Microsoft.MixedReality.Toolkit.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Petronas.Kiosk.UI
{
    public class Scr_ToggleGroupHelper : MonoBehaviour
    {
        [SerializeField]
        private bool deselectOthers = true;
        [SerializeField]
        private Interactable[] interactables;
        [SerializeField]
        private UnityEvent<int> OnToggleSelected;

        private int currentIndex = -1;

        private void Awake()
        {
            for (int i = 0; i < interactables.Length; i++)
            {
                interactables[i].CanSelect = true;
                interactables[i].CanDeselect = false;
            }
        }

        public void SelectToggle(int index)
        {
            if (index < 0 || index >= interactables.Length)
                return;

            currentIndex = index;
            if (deselectOthers)
            {
                for (int i = 0; i < interactables.Length; i++)
                {
                    if (interactables[i].IsToggled && i != currentIndex)
                    {
                        interactables[i].CanDeselect = true;
                        interactables[i].TriggerOnClick(true);
                        interactables[i].CanDeselect = false;
                    }
                }
            }

            OnToggleSelected?.Invoke(currentIndex);
        }

        public void DeselectAll()
        {
            for (int i = 0; i < interactables.Length; i++)
            {
                if (interactables[i].IsToggled)
                {
                    interactables[i].CanDeselect = true;
                    interactables[i].TriggerOnClick(true);
                    interactables[i].CanDeselect = false;
                }
            }
            currentIndex = -1;
        }
    }
}