using UnityEngine;

namespace Petronas.Kiosk.Interactives
{
    public class Scr_S1_ExampleController : MonoBehaviour
    {
        [SerializeField] private GameObject cube;
        [SerializeField] private GameObject sphere;

        public void ShowSphere()
        {
            cube.SetActive(false);
            sphere.SetActive(true);
        }
    }
}
