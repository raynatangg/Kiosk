using Microsoft.MixedReality.Toolkit.Input;
using Microsoft.MixedReality.Toolkit.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

[RequireComponent(typeof(NearInteractionTouchable))]
public class Scr_TouchableInteractable : MonoBehaviour, IMixedRealityTouchHandler
{
    //public TouchEvent OnTouchEnded;
    //public TouchEvent OnTouchStarted;
    //public TouchEvent OnWhileTouching;

    [SerializeField] private Pose handCoachPose;
    [Space(10)]

    /*
    [Tooltip("Minimum time for the user's hand to touch on the object's collider before invoking OnTouchRegistered(). To prevent false positives.")]
    [SerializeField] float minTouchTime = 0.5f;
    */

    [Space(10)]

    public UnityEvent OnTouchRegistered;

    /*
    float curTouchTime;
    bool isTouching = false;
    */


    void IMixedRealityTouchHandler.OnTouchCompleted(HandTrackingInputEventData eventData)
    {
        //OnTouchEnded.Invoke(eventData);

        OnTouchRegistered.Invoke();
        Scr_HandCoachManager.Instance.DisableHandCoach();

        /*
        curTouchTime = 0;
        isTouching = false;
        */
    }

    void IMixedRealityTouchHandler.OnTouchStarted(HandTrackingInputEventData eventData)
    {
        //OnTouchStarted.Invoke(eventData);

        /*
        isTouching = true;
        */

        Scr_HandCoachManager.Instance.DisableHandCoach();
        Scr_InteractionEffectSingleton.Instance.PlayTapInteraction(eventData.InputData);
    }

    void IMixedRealityTouchHandler.OnTouchUpdated(HandTrackingInputEventData eventData)
    {
        //OnWhileTouching.Invoke(eventData);
    }

    /*
    private void Update()
    {
        if (isTouching)
        {
            curTouchTime += 1 * Time.deltaTime;

            if (curTouchTime >= minTouchTime)
            {
                OnTouchRegistered.Invoke();
                Scr_HandCoachManager.Instance.DisableHandCoach();
                isTouching = false;
            }
        }
    }
    */

    public void UpdateHandCoach()
    {
        Scr_HandCoachManager.Instance.UpdateHandCoach(this.transform, handCoachPose);
    }
}