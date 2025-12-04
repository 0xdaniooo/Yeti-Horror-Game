using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PistolAmmoPickup : MonoBehaviour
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
            ammoScript.pistolAmmo += 18;
            Destroy(gameObject);
        }
    }
}
