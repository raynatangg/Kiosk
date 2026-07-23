using UnityEngine;

namespace Petronas.Kiosk.Utilities
{
    [RequireComponent(typeof(Renderer))]
    public class Scr_SelectionHint : MonoBehaviour
    {
        [SerializeField] private Color selectionColor = new Color(200f/255f, 200f/255f, 200f/255f);
        [SerializeField] private float emissionRate = 1.0f;
        [SerializeField] private bool applyToSharedMaterial;

        private Material[] materials;
        private float power;

        private void Awake()
        {
            if (enabled)
                OnEnable();
            else
                OnDisable();
        }

        private void OnEnable()
        {
            if (materials == null)
            {
                materials = (applyToSharedMaterial) ? GetComponent<Renderer>().sharedMaterials : GetComponent<Renderer>().materials;
            }

            foreach (Material material in materials)
            {
                material.SetFloat("_EnvironmentColorIntensity", 0f);
                material.SetColor("_EnvironmentColorX", selectionColor);
                material.SetColor("_EnvironmentColorY", selectionColor);
                material.SetColor("_EnvironmentColorZ", selectionColor);
            }
        }

        private void Update()
        {
            if (materials != null)
            {
                power = Mathf.Sin(Time.time * emissionRate) * Mathf.Sin(Time.time * emissionRate);
                foreach (Material material in materials)
                {
                    material.SetFloat("_EnvironmentColorIntensity", power);
                }
            }
        }

        private void OnDisable()
        {
            if (materials == null)
            {
                materials = (applyToSharedMaterial) ? GetComponent<Renderer>().sharedMaterials : GetComponent<Renderer>().materials;
            }

            foreach (Material material in materials)
            {
                material.SetFloat("_EnvironmentColorIntensity", 0f);
            }
        }
    }
}
