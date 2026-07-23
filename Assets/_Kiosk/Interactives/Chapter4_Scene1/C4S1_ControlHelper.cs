using Petronas.Kiosk.Scenes;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class C4S1_ControlHelper : MonoBehaviour
{
    public bool completedLabelPlayed = false;
    [Space(10)]

    public bool isLeftPressed = false;
    public bool isLeftVideo0Pressed = false;
    public bool isLeftVideo1Pressed = false;
    public bool isCenterPressed = false;
    public bool isRightPressed = false;

    [Space(10)]
    public GameObject leftArrow;
    public GameObject rightArrow;
    public GameObject centerArrow;
    public GameObject backArrow;

    [Space(10)]
    public GameObject endingLabel;
    public Scr_SceneController scr_SceneController;
    public Scr_TouchableInteractable video0_Touchable;
    public Scr_TouchableInteractable video1_Touchable;

    public void ResetStates()
    {
        isLeftPressed = false;
        isCenterPressed = false;
        isRightPressed = false;
        endingLabel.SetActive(false);
        isLeftVideo0Pressed = false;
        isLeftVideo1Pressed = false;
        completedLabelPlayed = false;
    } 

    public void CheckCurrentStates()
    {
        if (isLeftPressed && isCenterPressed && isRightPressed)
        {
            if (!completedLabelPlayed)
            {
                scr_SceneController.PlayNarration(7);
                endingLabel.SetActive(true);
                completedLabelPlayed = true;
            }
            return;
        }

        if (!isLeftPressed)
        {
            leftArrow.SetActive(true);
        }

        if (!isCenterPressed)
        {
            centerArrow.SetActive(true);
        }

        if (!isRightPressed)
        {
            rightArrow.SetActive(true);
        }

        backArrow.SetActive(true);
    }

    public void UpdateStates(string arrowPressed)
    {
        switch (arrowPressed)
        {
            case "Left":
                leftArrow.SetActive(false);
                isLeftPressed = true;
                break;

            case "Center":
                centerArrow.SetActive(false);
                isCenterPressed = true;
                break;

            case "Right":
                rightArrow.SetActive(false);
                isRightPressed = true;
                break;
        }
    }

    public void UpdateStates(int video)
    {
        switch (video)
        {
            case 0:
                //Left
                isLeftVideo0Pressed = true;
                break;

            case 1:
                //Right
                isLeftVideo1Pressed = true;
                break;
        }
    }

    public void CheckCurrentVideoStates()
    {
        if (isLeftVideo0Pressed && isLeftVideo1Pressed)
        {
            UpdateStates("Left");
            CheckCurrentStates();
            return;
        }

        if (!isLeftVideo0Pressed)
            video0_Touchable.UpdateHandCoach();

        if (!isLeftVideo1Pressed)
            video1_Touchable.UpdateHandCoach();
    }
}
