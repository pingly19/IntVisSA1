using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;


public class GameUIScript : MonoBehaviour
{
    public string playGame;
    public string mainMenu;
    public GameObject pauseButton;


    public void OnStartGame(string nextScene) 

    {
        Debug.Log("Next Scene Loaded.");
        SceneManager.LoadScene(playGame);
        Object.DontDestroyOnLoad(this.pauseButton);
    }

    public void PauseGame()

    {
        Debug.Log("Game Paused.");
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    
    {
        Debug.Log("Game Resumed.");
        Time.timeScale = 1f;
    }
    
    public void RestartGame()
    
    {
        Debug.Log("Game Restarted.");
        SceneManager.LoadScene(playGame);
    }

    public void MainMenu(int index)
    
    {
        Debug.Log("MainMenu.");
        SceneManager.LoadScene(mainMenu);
    }

    public void QuitApplication() 
    
    {
        Debug.Log("The Application has quit.");
        Application.Quit();
    }

}
    