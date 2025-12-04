using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public static bool gameIsPaused = false;
    public GameObject pauseMenuUI;
    public GameObject UI;
    public PlayerMovement moveScript;
    public AR_Script shootingScript0;
    public Pistol_Script shootingScript1;
    public Shotgun_Script shootingScript2;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Pause();
            UI.SetActive(false);
        }
    }

    public void Resume0()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        gameIsPaused = false;
        UI.SetActive(true);
    }

    public void Resume1()
    {
        pauseMenuUI.SetActive(false);
        Time.timeScale = 1f;
        gameIsPaused = false;
        UI.SetActive(true);
        moveScript.isGamePlayable = true;
        shootingScript0.gameIsPlayable = true;
        shootingScript1.gameIsPlayable = true;
        shootingScript2.gameIsPlayable = true;
    }

    public void Pause()
    {
        pauseMenuUI.SetActive(true);
        Time.timeScale = 0f;
        gameIsPaused = true;
        moveScript.isGamePlayable = false;
        shootingScript0.gameIsPlayable = false;
        shootingScript1.gameIsPlayable = false;
        shootingScript2.gameIsPlayable = false;
    }

    public void Menu()
    {
        //Time.timeScale = 1f; code may not be needed
        SceneManager.LoadScene("Menu");
    }

    public void Quit()
    {
        Application.Quit();
    }
}
