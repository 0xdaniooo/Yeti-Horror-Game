using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BearTrapScript : MonoBehaviour
{
    private PlayerMovement moveScript;
    private AI_YetiScript yetiMovement;
    public AI_WolfScript wolfMovement;
    private Transform trapPosition;
    private Transform playerPosition;
    private Transform yetiPosition;
    private Transform wolfPosition;

    public float playerTrappedTime = 10;
    public float yetiTrappedTime = 20;
    public float wolfTrappedTime = 20;
    private bool trapActivated = false;

    void Start()
    {
        moveScript = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
        playerPosition = GameObject.FindGameObjectWithTag("Player").GetComponent<Transform>();

        yetiMovement = GameObject.FindGameObjectWithTag("Yeti").GetComponent<AI_YetiScript>();
        yetiPosition = GameObject.FindGameObjectWithTag("Yeti").GetComponent<Transform>();

        trapPosition = GetComponent<Transform>();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (trapActivated == false)
        {
            if (other.CompareTag("Player"))
            {
                StartCoroutine(PlayerTrapped());
            }

            else if (other.CompareTag("Yeti"))
            {
                StartCoroutine(YetiTrapped());
            }

            else if (other.CompareTag("Wolf"))
            {
                wolfMovement = other.GetComponent<AI_WolfScript>();
                wolfPosition = other.GetComponent<Transform>();
                StartCoroutine(WolfTrapped());
            }
        }
    }

    IEnumerator PlayerTrapped()
    {
        moveScript.playerCanMove = false;
        playerPosition.transform.position = new Vector2 (trapPosition.transform.position.x, trapPosition.transform.position.y);
        trapActivated = true;
        yield return new WaitForSeconds(playerTrappedTime);
        moveScript.playerCanMove = true;
        Destroy(gameObject);
    }

    IEnumerator YetiTrapped()
    {
        yetiMovement.yetiCanMove = false;
        yetiPosition.transform.position = new Vector2 (trapPosition.transform.position.x, trapPosition.transform.position.y);
        trapActivated = true;
        yield return new WaitForSeconds(yetiTrappedTime);
        yetiMovement.yetiCanMove = true;
        Destroy(gameObject);
    }

    IEnumerator WolfTrapped()
    {
        wolfMovement.wolfCanMove = false;
        wolfPosition.transform.position = new Vector2 (trapPosition.transform.position.x, trapPosition.transform.position.y);
        trapActivated = true;
        yield return new WaitForSeconds(wolfTrappedTime);
        wolfMovement.wolfCanMove = true;
        Destroy(gameObject);
    }
}
