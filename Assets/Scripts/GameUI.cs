using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;


public class GameUIScript : MonoBehaviour
{
    public void OnStartGame(string nextScene) 

    {
        Debug.Log("Next Scene Loaded.");
        SceneManager.LoadScene(nextScene);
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
    
    public void RestartGame(int index)
    
    {
        Debug.Log("Game Restarted.");
        SceneManager.GetSceneAt(index);
    }

    public void MainMenu(int index)
    
    {
        Debug.Log("MainMenu.");
        SceneManager.GetSceneAt(index);
    }

    public void QuitApplication() 
    
    {
        Debug.Log("The Application has quit.");
        Application.Quit();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
