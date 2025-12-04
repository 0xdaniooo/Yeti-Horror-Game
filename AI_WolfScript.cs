using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AI_WolfScript : MonoBehaviour
{
    public float attackDistance;
    public float speed;
    private float waitTime;
    public float startWaitTime;

    public Transform player;
    public Transform[] moveSpots;
    public GameObject[] moveSpotsC;
    public HealthbarScript healthScript;
    private int randomSpot;
    public float wolfHealth = 50f;
    public bool wolfCanMove = true;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
        healthScript = GameObject.FindGameObjectWithTag("HealBar").GetComponent<HealthbarScript>();
        moveSpotsC = GameObject.FindGameObjectsWithTag("WolfSpot");
        moveSpots = new Transform[moveSpotsC.Length];

        for (int i = 0; i < moveSpotsC.Length; i++)
        {
            moveSpots [i] = moveSpotsC[i].transform;
        }

        waitTime = startWaitTime;
        randomSpot = Random.Range(0, moveSpots.Length);
    }

    void Update()
    {
        if (wolfCanMove == true)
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

        if (wolfHealth <= 0)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            healthScript.health -= 2;
        }

        if (other.CompareTag("Bullet"))
        {
            wolfHealth -= 10f;
        }
    }
}
