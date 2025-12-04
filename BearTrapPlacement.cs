using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BearTrapPlacement : MonoBehaviour
{
    public GameObject bearTrap;
    private Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();
    }

    public void TrapPlacement()
    {
        Vector2 playerPosition = new Vector2 (player.position.x, player.position.y - 1);
        Instantiate (bearTrap, playerPosition, Quaternion.identity);
        Destroy(gameObject);
    }
}
