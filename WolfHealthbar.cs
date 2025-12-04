using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class WolfHealthbar : MonoBehaviour
{
    private AI_WolfScript wolfScript;
    private float maxWolfHealth = 50f;
    Image wolfHealthbar;

    void Start()
    {
        wolfScript = GetComponentInParent<AI_WolfScript>();
        wolfHealthbar = GetComponent<Image>();
        
        wolfScript.wolfHealth = maxWolfHealth;
    }

    void Update()
    {
        wolfHealthbar.fillAmount = wolfScript.wolfHealth / maxWolfHealth;
    }
}
