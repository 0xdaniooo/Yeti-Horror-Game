using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CannedBeansItem : MonoBehaviour
{
    public PlayerStats statScript;
    public HealthbarScript healthScript;

    void Start()
    {
        statScript = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerStats>();
        healthScript = GameObject.FindGameObjectWithTag("HealBar").GetComponent<HealthbarScript>();
    }

    public void Eat()
    {
        statScript.thirst += 30;
        statScript.hunger += 30;
        healthScript.health += 20;
        Destroy(gameObject);
    }
}
