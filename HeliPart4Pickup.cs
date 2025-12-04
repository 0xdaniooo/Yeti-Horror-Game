using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeliPart4Pickup : MonoBehaviour
{
    public GameObject heliPart4;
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
            Instantiate(heliPart4, heliInventory.yellowHeliPart.transform);
            heliScript.hasYellowPart = true;
            Destroy(gameObject);
        }
    }
}
