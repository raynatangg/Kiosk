using System;
using UnityEngine;
using UnityEngine.Events;

namespace Petronas.Kiosk.Interactives
{
    public class Scr_InteractiveController : MonoBehaviour
    {
        [SerializeField] private bool activeOnSceneStart = true;
        [SerializeField] private SceneEvent sceneEvent;

        public void OnSceneStart()
        {
            if (activeOnSceneStart)
                gameObject.SetActive(true);

            sceneEvent.OnSceneStart?.Invoke();
        }

        public void OnSceneEnd()
        {
            sceneEvent.OnSceneEnd?.Invoke();
            gameObject.SetActive(false);
        }

        [Serializable]
        public struct SceneEvent
        {
            public UnityEvent OnSceneStart;
            public UnityEvent OnSceneEnd;
        }
    }
}
