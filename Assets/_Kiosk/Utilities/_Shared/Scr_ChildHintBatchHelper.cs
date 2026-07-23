using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Petronas.Kiosk.Utilities;

public class Scr_ChildHintBatchHelper : MonoBehaviour
{
   public void UpdateAllChildSelectionHint(bool state)
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            transform.GetChild(i).GetComponent<Scr_SelectionHint>().enabled = state;
        }
    }
}
