using Petronas.Kiosk.Interactives;
using Petronas.Kiosk.Scenes;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chapter3Scene3_RocketHelper : MonoBehaviour
{
    private int curAnimCount = 0;
    [SerializeField]
    Scr_SceneController scr_SceneController;

    [SerializeField] Scr_AnimationEvents cloudAnim;
    [SerializeField] Scr_AnimationEvents icon_A;
    [SerializeField] Scr_AnimationEvents icon_B;
    [SerializeField] Scr_AnimationEvents icon_C;
    [SerializeField] Scr_AnimationEvents icon_D;
    [SerializeField] Scr_AnimationEvents icon_E;

    public void ResetCurrentAnimCount()
    {
        curAnimCount = 0;
    }

    public void OnInteracted()
    {
        cloudAnim.PlayAnimation("FlyOut");
    }

    public void PlayNextSequence()
    {
        curAnimCount++;

        switch (curAnimCount)
        {
            case 1:
                icon_A.PlayAnimation("Appear");
                scr_SceneController.PlayNarration(7);
                break;

            case 2:
                icon_B.PlayAnimation("Appear");
                scr_SceneController.PlayNarration(10);
                break;

            case 3:
                icon_C.PlayAnimation("Appear");
                scr_SceneController.PlayNarration(13);
                break;

            case 4:
                icon_D.PlayAnimation("Appear");
                scr_SceneController.PlayNarration(16);
                break;

            case 5:
                icon_E.PlayAnimation("Appear");
                scr_SceneController.PlayNarration(19);
                break;
        }
    }
}
