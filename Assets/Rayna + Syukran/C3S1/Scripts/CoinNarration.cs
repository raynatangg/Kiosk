using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Petronas.Kiosk.Scenes
{
    public class CoinNarration : MonoBehaviour
    {
        public GameObject indicator;
        public Scr_SceneController sceneController;

        public void StartCoinNarration()
        {
            indicator.SetActive(true);
            sceneController.PlayNarration(3);
        }      
    }
}

