using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shotgun_Pickup : MonoBehaviour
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
            Instantiate(itemButton, weaponsScript.Shotgun_Slot.transform);
            Destroy(gameObject);
        }
    }
}
