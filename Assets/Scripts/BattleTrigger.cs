
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class BattleTrigger : MonoBehaviour
{
    private bool playerInRange = false;

    public string battleSceneName = "TB Arena - ShauryaP";

    void Update()
    {
        if (playerInRange && Keyboard.current != null)
        {
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                EnterBattle();
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            Debug.Log("Press E to battle!");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            Debug.Log("You left the enemy.");
        }
    }

    void EnterBattle()
    {
        Debug.Log("Entering battle arena!");

        SceneManager.LoadScene(battleSceneName);
    }
}
