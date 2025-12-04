using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorInteractMessage : MonoBehaviour
{
    public DoorInteractionScript doorScript;

    public void ButtonPress()
    {
        doorScript.DoorInteractAction();
    }
}
