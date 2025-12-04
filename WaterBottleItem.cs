using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterBottleItem : MonoBehaviour
{
    public PlayerStats statScript;
    public HealthbarScript healthScript;

    void Start()
    {
        statScript = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerStats>();
        healthScript = GameObject.FindGameObjectWithTag("HealBar").GetComponent<HealthbarScript>();
    }

    public void Drink()
    {
        statScript.thirst += 40;
        healthScript.health += 40;
        Destroy(gameObject);
    }
}
