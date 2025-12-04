using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HelicopterInteractButton : MonoBehaviour
{
    public HelicopterInteractions heliScript;

    public void ButtonUse()
    {
        heliScript.HelicopterInteract();
    }
}
