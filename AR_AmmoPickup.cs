using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AR_AmmoPickup : MonoBehaviour
{
    private AmmunitionManager ammoScript;

    void Start()
    {
        ammoScript = GameObject.Find("AmmoManager").GetComponent<AmmunitionManager>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            ammoScript.arAmmo += 40;
            Destroy(gameObject);
        }
    }
}
