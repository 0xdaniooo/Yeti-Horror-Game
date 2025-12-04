using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeliPart2Pickup : MonoBehaviour
{
    public GameObject heliPart2;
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
            Instantiate(heliPart2, heliInventory.greenHeliPart.transform);
            heliScript.hasGreenPart = true;
            Destroy(gameObject);
        }
    }
}
