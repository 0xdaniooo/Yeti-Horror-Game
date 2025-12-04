using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuButtonsScript : MonoBehaviour
{
    private int mainLevel = 1;

    public void StartGame()
    {
        SceneManager.LoadScene(mainLevel);
    }

    public void HowToPlay()
    {

    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
