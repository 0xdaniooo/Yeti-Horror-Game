using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TimerScript : MonoBehaviour
{
    public Text countdownText;
    public float timerValue;

    private float timer;
    private bool canCount = true;
    private bool doOnce = false;

    public GameObject timerUI;

    void Start()
    {
        timer = timerValue;
    }

    void Update()
    {
        if (timer >= 0.0f && canCount)
        {
            timer -= Time.deltaTime;
            countdownText.text = timer.ToString("F");
        }

        else if (timer <= 0.0f && !doOnce)
        {
            canCount = false;
            doOnce = true;
            countdownText.text = "0.00";
            timer = 0.0f;
            timerUI.GetComponent<TimeExpiredScreen>().TimeExpired();
        }
    }
}
