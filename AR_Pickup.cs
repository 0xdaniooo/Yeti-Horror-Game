using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AR_Pickup : MonoBehaviour
{
    public GameObject itemButton;
    public WeaponsInventory weaponsScript;

    void Start()
    {
        weaponsScript = GameObject.FindGameObjectWithTag("Player").GetComponent<WeaponsInventory>();
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
           Instantiate(itemButton, weaponsScript.AR_Slot.transform);
           Destroy(gameObject);
        }
    }
}
