using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitButtonFunctions : MonoBehaviour
{
    public AR_Script FNFAL_Script;
    public Slot slotScript;

    void Start()
    {
        FNFAL_Script = GameObject.FindGameObjectWithTag("Player").GetComponent<AR_Script>();
        slotScript = GameObject.Find("Slot(1)").GetComponent<Slot>();
    }

    public void AR_Remove()
    {
        FNFAL_Script.hasAR = false;
        slotScript.DropItem();
    }
}
