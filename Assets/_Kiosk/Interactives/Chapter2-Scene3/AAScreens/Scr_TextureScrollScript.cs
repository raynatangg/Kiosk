using UnityEngine;

namespace Petronas.Kiosk.Interactives
{
    [RequireComponent(typeof(Renderer))]
    public class Scr_TextureScrollScript : MonoBehaviour
    {
        [SerializeField] private float scrollY = 0.5f;
        [SerializeField] private int matNumber;

        private Renderer renderer;

        private void Awake()
        {
            renderer = GetComponent<Renderer>();
        }

        private void Update()
        {
            float OffsetY = Time.time * scrollY;
            renderer.sharedMaterials[matNumber].mainTextureOffset = new Vector2(0, OffsetY);
        }
    }
}
