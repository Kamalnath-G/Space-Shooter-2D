using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{   
    public void LoadSinglePLayerGame()
    {
        SceneManager.LoadScene(1);   //Load Game Scene
    }
    public void LoadCoOpMode()
    {
        SceneManager.LoadScene(2);
    }
}
