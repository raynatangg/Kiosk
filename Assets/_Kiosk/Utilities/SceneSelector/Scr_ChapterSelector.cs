using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Microsoft.MixedReality.Toolkit.UI;
using TMPro;

public class Scr_ChapterSelector : MonoBehaviour
{
    [SerializeField] List<Interactable> chapter1Buttons;
    [SerializeField] List<Interactable> chapter2Buttons;
    [SerializeField] List<Interactable> chapter3Buttons;
    [SerializeField] List<Interactable> chapter4Buttons;

    [SerializeField] Material disabledButtonMat;
    [SerializeField] Color disabledColor;

    public void UpdateButtons(int chapter)
    {
        //switch (chapter)
        //{
        //    case 1:
        //        for (int i = 0; i < chapter1Buttons.Count; i++)
        //        {
        //            chapter1Buttons[i].IsEnabled = false;

        //            //Forcefully change the button's material to a greyout version
        //            chapter1Buttons[i].GetComponent<PressableButtonHoloLens2>().CompressableButtonVisuals.transform.GetChild(0).GetChild(1).GetComponent<MeshRenderer>().material = disabledButtonMat;
        //            chapter1Buttons[i].GetComponent<PressableButtonHoloLens2>().MovingButtonIconText.transform.GetChild(0).GetComponent<TextMeshPro>().color = disabledColor;
        //        }
        //        break;

        //    case 2:
        //        for (int i = 0; i < chapter2Buttons.Count; i++)
        //        {
        //            chapter2Buttons[i].IsEnabled = false;

        //            //Forcefully change the button's material to a greyout version
        //            chapter2Buttons[i].GetComponent<PressableButtonHoloLens2>().CompressableButtonVisuals.transform.GetChild(0).GetChild(1).GetComponent<MeshRenderer>().material = disabledButtonMat;
        //            chapter2Buttons[i].GetComponent<PressableButtonHoloLens2>().MovingButtonIconText.transform.GetChild(0).GetComponent<TextMeshPro>().color = disabledColor;
        //        }
        //        break;

        //    case 3:
        //        for (int i = 0; i < chapter3Buttons.Count; i++)
        //        {
        //            chapter3Buttons[i].IsEnabled = false;

        //            //Forcefully change the button's material to a greyout version
        //            chapter3Buttons[i].GetComponent<PressableButtonHoloLens2>().CompressableButtonVisuals.transform.GetChild(0).GetChild(1).GetComponent<MeshRenderer>().material = disabledButtonMat;
        //            chapter3Buttons[i].GetComponent<PressableButtonHoloLens2>().MovingButtonIconText.transform.GetChild(0).GetComponent<TextMeshPro>().color = disabledColor;
        //        }
        //        break;

        //    case 4:
        //        for (int i = 0; i < chapter4Buttons.Count; i++)
        //        {
        //            chapter4Buttons[i].IsEnabled = false;

        //            //Forcefully change the button's material to a greyout version
        //            chapter4Buttons[i].GetComponent<PressableButtonHoloLens2>().CompressableButtonVisuals.transform.GetChild(0).GetChild(1).GetComponent<MeshRenderer>().material = disabledButtonMat;
        //            chapter4Buttons[i].GetComponent<PressableButtonHoloLens2>().MovingButtonIconText.transform.GetChild(0).GetComponent<TextMeshPro>().color = disabledColor;
        //        }
        //        break;
        //}
    }
}
