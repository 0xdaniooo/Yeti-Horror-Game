using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrayConversionTest : MonoBehaviour
{
    public Transform player;
    public GameObject[] moveSpotsArrayConversion;
    public Transform[] moveSpots;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();

        moveSpotsArrayConversion = GameObject.FindGameObjectsWithTag("WolfSpot");

        moveSpots = new Transform[moveSpotsArrayConversion.Length];

        for(int i = 0; i < moveSpotsArrayConversion.Length; i++)
        {
            moveSpots [i] = moveSpotsArrayConversion[i].transform;
        }
    }
}
