using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeliPart1Pickup : MonoBehaviour
{
    public GameObject heliPart;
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
            Instantiate(heliPart, heliInventory.redHeliPart.transform);
            heliScript.hasRedPart = true;
            Destroy(gameObject);
        }
    }
}
