using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
        // using System.Linq;
        // using System;
        // using UnityEngine.UI;





 public class GameUIScript : MonoBehaviour

{
            public string playGame;
            public string mainMenu;
            public GameObject pauseButton;
            public int currentSceneIndex;
            public GameObject pauseMenu;
            
        //      private static readonly Dictionary<EventSystem, Component> disallowMultipleInstancesOfTypes = new Dictionary<EventSystem, Component>();
        
        //     [SerializeField]
        //     private Component disallowMultipleInstancesOf; // drag EventSystem component to this field
        
        //     private void Awake()
        //     {
        //         if(transform.parent != null)
        //         {
        //             Debug.LogError("DontDestroyOnLoad can only be attached to GameObjects in the root of the scene hierarchy.", this);
        //         }
        //         else
        //         {
        //             DontDestroyOnLoad(gameObject);
        //         }

        //         if(disallowMultipleInstancesOf != null)
        //         {
        //             var type = disallowMultipleInstancesOf.GetType();
        //             if(disallowMultipleInstancesOfTypes.TryGetValue(type, out var firstInstance) && firstInstance != null)
        //             {
        //                 Destroy(gameObject); // destroy duplicate instances
        //             }
        //             else
        //             {
        //                 disallowMultipleInstancesOfTypes[type] = disallowMultipleInstancesOf;
        //             }
        //         }
        //     }
        
        //     // automatically assigns any other non-transform component found on the same GameObject
        //     // to the 'Disallow Multiple Instances Of' field.
        //     private void Reset() => disallowMultipleInstancesOf = GetComponents<Component>().Where(c => c != transform && c != this).FirstOrDefault();

        //     private void OnValidate()
        //     {
        //         if(transform.parent != null)
        //         {
        //             Debug.LogError("DontDestroyOnLoad can only be attached to GameObjects in the root of the scene hierarchy.", this);
        //         }
        //     }

    public Vector3 playerStartPos,buffer; 
    public Quaternion playerStartRot;


    public void OnStart() 
    {
            playerStartPos = GameSession.playerPosition;
            playerStartRot = GameSession.playerRotation; 
    }



    void Update()

    {
        currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

        if (Input.GetKeyDown("escape"))
        {
            pauseMenu.SetActive(true);
            Time.timeScale = 0f;
        }              
    }


    public void OnStartGame(string nextScene) 

    {
        Debug.Log("Next Scene Loaded.");
        SceneManager.LoadScene(playGame);
        Object.DontDestroyOnLoad(this.pauseButton);
    }

    public void OptionsMenu()
    
    {
        Debug.Log("Game scene is" + currentSceneIndex);
        SceneManager.LoadScene(currentSceneIndex);
        Time.timeScale = 1f;
    }


    public void PauseGame()

    {
        Debug.Log("Game Paused.");
        Time.timeScale = 0f;
        if (pauseMenu.activeSelf)
        {
            pauseMenu.SetActive(false);
        }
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
        GameSession.playerPosition = playerStartPos;
        GameSession.playerRotation = playerStartRot;
        Time.timeScale = 1f;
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
    