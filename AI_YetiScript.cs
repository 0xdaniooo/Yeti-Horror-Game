using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AI_YetiScript : MonoBehaviour
{
    public float attackDistance;
    public float speed;
    private float waitTime;
    public float startWaitTime;

    public Transform player;
    public Transform[] moveSpots;
    public HealthbarScript healthScript;
    private int randomSpot;
    public float yetiHealth = 100f;
    public bool yetiCanMove = true;

    void Start()
    {
        waitTime = startWaitTime;
        randomSpot = Random.Range(0, moveSpots.Length);
    }

    void Update() // place all existing code in one if statement; if yeti in regular area play this if in cave play other code. All code to be palced under a bool which will be used with bear traps
    {
        if (yetiCanMove == true)
        {
            float distToPlayer = Vector2.Distance(transform.position, player.position);

            if (distToPlayer < attackDistance)
            {
                transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
            }

            else
            {
                transform.position = Vector2.MoveTowards(transform.position, moveSpots[randomSpot].position, speed * Time.deltaTime);

                if (Vector2.Distance(transform.position, moveSpots[randomSpot].position) < 0.2f)
                {
                    if (waitTime <= 0)
                    {
                        randomSpot = Random.Range(0, moveSpots.Length);
                        waitTime = startWaitTime;
                    }

                    else
                    {
                        waitTime -= Time.deltaTime;
                    }
                }
            }

            if (transform.position.x < player.position.x)
            {
                transform.localScale = new Vector2(-1, 1);
            }

            else
            {
                transform.localScale = new Vector2(1, 1);
            }
        }

        if (yetiHealth <= 0)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            healthScript.health -= 5;
        }

        if (other.CompareTag("Bullet"))
        {
            yetiHealth -= 5f;
        }
    }
}
