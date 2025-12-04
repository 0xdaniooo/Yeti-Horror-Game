using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeliPart5Pickup : MonoBehaviour
{
    public GameObject HeliPart5;
    public HeliPartsInventory heliInventory;
    private HelicopterInteractions heliScript;

    void Start()
    {
        heliInventory = GameObject.FindGameObjectWithTag("Player").GetComponent<HeliPartsInventory>();
        heliScript = GameObject.FindGameObjectWithTag("Helicopter").GetComponent<HelicopterInteractions>();
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Instantiate(HeliPart5, heliInventory.orangeHeliPart.transform);
            heliScript.hasOrangePart = true;
            Destroy(gameObject);
        }    
    }
}
