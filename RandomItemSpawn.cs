using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomItemSpawn : MonoBehaviour
{
    public GameObject[] items;
    public Transform spawnPoint;
    private int rand;
    public float startTimeSpawn;
    public float timeToSpawn;
    public bool spawnerObstructed = false;

    void Start()
    {
        timeToSpawn = startTimeSpawn;
    }

    void Update()
    {
        if (spawnerObstructed == false)
        {
            if (timeToSpawn <= 0)
            {
                rand = Random.Range (0, items.Length);
                Instantiate (items[rand], spawnPoint.transform.position, Quaternion.identity);
                timeToSpawn = startTimeSpawn;
            }

            else
            {
                timeToSpawn -= Time.deltaTime;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        spawnerObstructed = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        spawnerObstructed = false;
    }
}
