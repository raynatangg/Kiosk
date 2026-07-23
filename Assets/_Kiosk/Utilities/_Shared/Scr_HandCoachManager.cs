using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scr_HandCoachManager : MonoBehaviour
{
    public static Scr_HandCoachManager Instance;
    [SerializeField] Transform handCoach;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(this);
    }

    public void UpdateHandCoach(Transform newParent, Pose newPose)
    {
        handCoach.parent = newParent;
        handCoach.localPosition = newPose.position;
        handCoach.localRotation = newPose.rotation;

        handCoach.GetChild(0).gameObject.SetActive(true);
    }

    public void DisableHandCoach()
    {
        handCoach.parent = null;
        handCoach.localScale = Vector3.one * 0.5f;
        handCoach.GetChild(0).gameObject.SetActive(false);
    }
}
