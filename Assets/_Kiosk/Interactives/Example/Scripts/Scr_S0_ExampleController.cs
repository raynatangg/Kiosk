using UnityEngine;

namespace Petronas.Kiosk.Interactives
{
    public class Scr_S0_ExampleController : MonoBehaviour
    {
        [SerializeField] private GameObject cube;
        [SerializeField] private GameObject sphere;

        public void ShowCube()
        {
            cube.SetActive(true);
            sphere.SetActive(false);
        }
    }
}
