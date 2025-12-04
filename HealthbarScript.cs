using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthbarScript : MonoBehaviour
{
    Image healthBar;
    public float maxHealth = 100f;
    public float health;

    public GameOverScreen gameOverScript;

    void Start()
    {
        healthBar = GetComponent<Image>();
        health = maxHealth;
    }

    void Update()
    {
        healthBar.fillAmount = health / maxHealth;
        health = Mathf.Clamp(health, 0, 100f);

        if (health <= 0)
        {
            gameOverScript.PlayerDead();
        }
    }
}
