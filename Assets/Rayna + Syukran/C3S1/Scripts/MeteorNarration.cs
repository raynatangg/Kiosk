using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Petronas.Kiosk.Scenes
{
    public class MeteorNarration : MonoBehaviour
    {
        public GameObject indicator;

        public void StartMeteorAnim()
        {
            indicator.SetActive(true);
        }

    }
}

