using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    bool _isGameOver = false;

    private void Update()
    {
        if (_isGameOver == true && Input.GetKeyUp(KeyCode.R))
        {
            SceneManager.LoadScene(1);      //Current Game Index
        }

        if(Input.GetKeyUp(KeyCode.Escape))
        {
            SceneManager.LoadScene(0);
            if(Input.GetKeyUp(KeyCode.Escape))
            {
                Application.Quit();
            }
        }

    }

    public void GameOver()
    {
        _isGameOver = true;
    }
}
