using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScreen : MonoBehaviour
{
    public GameObject gameOverScreen;
    public GameObject UI;
    public PlayerMovement moveScript;
    public AR_Script shootingScript0;
    public Pistol_Script shootingScript1;
    public Shotgun_Script shootingScript2;

    public void PlayerDead()
    {
        gameOverScreen.SetActive(true);
        Time.timeScale = 0f;
        // Cursor.visible = true; code may not be needed
        moveScript.isGamePlayable = false;
        shootingScript0.gameIsPlayable = false;
        shootingScript1.gameIsPlayable = false;
        shootingScript2.gameIsPlayable = false;
        UI.SetActive(false);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        UI.SetActive(true);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Menu()
    {
        // Time.timescale = 1f; code may not be needed
        // gameOverScreen.SetActive(false); code may not be needed
        SceneManager.LoadScene("Menu");
    }

    public void Quit()
    {
        Application.Quit();
    }
}
