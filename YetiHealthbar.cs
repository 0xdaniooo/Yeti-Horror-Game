using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class YetiHealthbar : MonoBehaviour
{
    public AI_YetiScript yetiScript;
    private float maxYetiHealth = 100f;
    Image yetiHealthbar;

    void Start()
    {
        yetiHealthbar = GetComponent<Image>();

        yetiScript.yetiHealth = maxYetiHealth;
    }

    void Update()
    {
        yetiHealthbar.fillAmount = yetiScript.yetiHealth / maxYetiHealth;
    }
}
