using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;


public class GameUI : MonoBehaviour
{
    public void OnStartGame(string nextScene) 

    {
        Debug.Log("Next Scene Loaded.");
        SceneManager.LoadScene(nextScene);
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
