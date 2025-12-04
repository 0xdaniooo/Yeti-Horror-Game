using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Toolkit : MonoBehaviour
{
    public GameObject toolkit;
    private HeliPartsInventory heliInventory;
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
            Instantiate(toolkit, heliInventory.toolkit.transform);
            heliScript.hasToolkit = true;
            Destroy(gameObject);
        }
    }
}
