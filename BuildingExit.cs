using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildingExit : MonoBehaviour
{
    public GameObject player;
    public Transform targetExitLocation;

    void OnTriggerEnter2D(Collider2D other)
    {
        player.transform.position = new Vector2 (targetExitLocation.transform.position.x, targetExitLocation.transform.position.y);
    }
}
