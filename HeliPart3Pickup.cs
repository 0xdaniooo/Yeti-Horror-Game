using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeliPart3Pickup : MonoBehaviour
{
    public GameObject heliPart3;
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
            Instantiate(heliPart3, heliInventory.blueHeliPart.transform);
            heliScript.hasBluePart = true;
            Destroy(gameObject);
        }
    }
}
