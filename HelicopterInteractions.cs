using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HelicopterInteractions : MonoBehaviour
{
    public bool hasRedPart = false;
    public bool hasGreenPart = false;
    public bool hasBluePart = false;
    public bool hasYellowPart = false;
    public bool hasOrangePart = false;
    public bool hasToolkit = false;
    public GameObject interactionButton;
    public Text helicopterUpdateText;
    public GameObject helicopterUpdateObject;

    public void HelicopterInteract()
    {
        interactionButton.SetActive(false);

        if (hasToolkit == true)
        {
            if (hasRedPart && hasGreenPart && hasBluePart && hasYellowPart && hasOrangePart == true)
            {
                StartCoroutine(HelicopterRepaired());
            }

            else
            {
                StartCoroutine(NeedMoreParts());
            }
        }

        else
        {
            StartCoroutine(NeedToolkitMessage());
        }
    }


   void OnTriggerEnter2D(Collider2D other)
   {
       interactionButton.SetActive(true);
   }

   void OnTriggerExit2D(Collider2D other)
   {
       interactionButton.SetActive(false);
   }

   IEnumerator HelicopterRepaired()
   {
       helicopterUpdateText.text = "Helicopter is repaired!!!";
       helicopterUpdateObject.SetActive(true);
       yield return new WaitForSeconds(3);
       helicopterUpdateObject.SetActive(false);
       //SceneManager.LoadScene("GameEnd");             //different endings
   }

   IEnumerator NeedToolkitMessage()
   {
       helicopterUpdateText.text = "You need a toolkit";
       helicopterUpdateObject.SetActive(true);
       yield return new WaitForSeconds(2);
       helicopterUpdateObject.SetActive(false);
   }

   IEnumerator NeedMoreParts()
   {
       helicopterUpdateText.text = "You need more parts to proceed";
       helicopterUpdateObject.SetActive(true);
       yield return new WaitForSeconds(2);
       helicopterUpdateObject.SetActive(false);
   }

}
