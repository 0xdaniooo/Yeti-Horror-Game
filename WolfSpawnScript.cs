using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WolfSpawnScript : MonoBehaviour
{
    public Transform spawnLocation;
    public GameObject wolfPrefab;
    public float spawnWaitTime;
    public float spawnDelayTime;

    void Start()
    {
        InvokeRepeating("SpawnWolf", spawnWaitTime, spawnDelayTime);
    }

    public void SpawnWolf()
    {
        Instantiate(wolfPrefab, spawnLocation.position, spawnLocation.rotation);
    }
}
