using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStats : MonoBehaviour
{
    public Image hungerBar;
    public Image thirstBar;
    public HealthbarScript healthScript;

    public float maxHunger = 100f;
    public float hunger;
    public float hungerOverTime;

    public float maxThirst = 100f;
    public float thirst;
    public float thirstOverTime;

    public float minAmount = 5f;
    public float healthOverTime;

    void Start()
    {
        hunger = maxHunger;
        thirst = maxThirst;
    }

    void Update()
    {
        hunger -= hungerOverTime * Time.deltaTime;
        thirst -= thirstOverTime * Time.deltaTime;

        hungerBar.fillAmount = hunger / maxHunger;
        thirstBar.fillAmount = thirst / maxThirst;

        if (hunger <= minAmount || thirst <= minAmount)
        {
            healthScript.health -= healthOverTime * Time.deltaTime;
        }

        hunger = Mathf.Clamp(hunger, 0, 100f);
        thirst = Mathf.Clamp(thirst, 0, 100f);
    }
}