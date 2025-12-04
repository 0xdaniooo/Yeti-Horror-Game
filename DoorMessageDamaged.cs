using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorMessageDamaged : MonoBehaviour
{
    public DoorInteractionDamaged doorScript;

    public void ButtonPress()
    {
        doorScript.DoorInteractAction();
    }
}
