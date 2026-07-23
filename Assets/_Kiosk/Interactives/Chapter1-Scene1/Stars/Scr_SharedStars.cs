using Petronas.Kiosk.Scenes;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Petronas.Kiosk.Interactives
{
    public class Scr_SharedStars : MonoBehaviour
    {
        [SerializeField] private List<int> appearScenes;

        private void Awake()
        {
            Scr_SceneManager.OnSceneChanged += OnSceneChanged;
            gameObject.SetActive(false);
        }

        private void OnSceneChanged(int newSceneIndex)
        {
            gameObject.SetActive(appearScenes.Contains(newSceneIndex));
        }
    }
}
