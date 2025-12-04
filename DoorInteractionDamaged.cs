using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorInteractionDamaged : MonoBehaviour
{
    public GameObject player;
    public GameObject doorButton;
    public Transform targetLocation;
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            doorButton.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            doorButton.SetActive(false);
        }
    }

    public void DoorInteractAction()
    {
        StartCoroutine(EnterBuilding());
    }

    IEnumerator EnterBuilding()
    {
        anim.SetBool("doorOpeningD", true);
        yield return new WaitForSeconds(1);
        anim.SetBool("doorOpeningD", false);
        player.transform.position = new Vector2 (targetLocation.transform.position.x, targetLocation.transform.position.y);
    }
}
