using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Petronas.Kiosk.Scenes
{
    public class MagnetNarration : MonoBehaviour
    {
        public GameObject indicator;
        public Scr_SceneController sceneController;

        public void StartMagnetNarration()
        {
            indicator.SetActive(true);
            sceneController.PlayNarration(2);
        }      
    }
}

