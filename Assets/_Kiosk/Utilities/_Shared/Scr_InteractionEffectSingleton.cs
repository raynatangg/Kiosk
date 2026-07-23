using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scr_InteractionEffectSingleton : MonoBehaviour
{
    public static Scr_InteractionEffectSingleton Instance;
    [SerializeField] GameObject effect;
    Vector3 originalScale;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(this);

        originalScale = effect.transform.localScale;
    }

    public void PlayTapInteraction(Vector3 position)
    {
        effect.transform.localPosition = position;

        effect.SetActive(true);
        Invoke(nameof(DisableVFX), 1.5f);
    }

    public void DisableVFX()
    {
        effect.SetActive(false);
    }
}
