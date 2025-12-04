using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CaveScript : MonoBehaviour
{
    public GameObject player;
    public Transform targetLocation;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(Cave());
        }    
    }

    IEnumerator Cave()
    {
        yield return new WaitForSeconds(1);
        player.transform.position = new Vector2 (targetLocation.transform.position.x, targetLocation.transform.position.y);
    }
}
