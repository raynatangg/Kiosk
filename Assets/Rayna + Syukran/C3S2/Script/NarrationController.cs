using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

namespace Petronas.Kiosk.Scenes
{
    public class NarrationController : MonoBehaviour
    {
        public Scr_SceneController sceneController;
        public int index;
        public GameObject backPlate;
        public GameObject rocket;
        public GameObject prevRocket;
        public void PlayNarration()
        {
            sceneController.PlayNarration(index);
            backPlate.SetActive(true);
            rocket.SetActive(true);
            prevRocket.SetActive(false);
            
        }
    }
}


