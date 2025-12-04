using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameEndScript : MonoBehaviour
{
    private int menu = 0;

    public void ReturnToMemu()
    {
        SceneManager.LoadScene(menu);
    }
}
