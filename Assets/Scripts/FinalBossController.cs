
using UnityEngine;
using UnityEngine.InputSystem;

public class FinalBossController : MonoBehaviour
{
    [Header("Required Enemy IDs")]
    public string[] requiredEnemyIds =
    {
        "wise_mouse_tutorial_01",
        "Fox",
        "crane_spam_01"
    };

    [Header("Boss Models")]
    public GameObject goodEndingEnemy;
    public GameObject badEndingEnemy;

    [Header("Ending UI Panels")]
    public GameObject goodEndingPanel;
    public GameObject badEndingPanel;

    private bool playerInRange = false;
    private bool allEnemiesDefeated;

    void Start()
    {
        Time.timeScale = 1f;

        allEnemiesDefeated =
            GameSession.AreAllEnemiesDefeated(requiredEnemyIds);

        Debug.Log("ALL ENEMIES DEFEATED: " + allEnemiesDefeated);

        if (goodEndingEnemy != null)
            goodEndingEnemy.SetActive(allEnemiesDefeated);

        if (badEndingEnemy != null)
            badEndingEnemy.SetActive(!allEnemiesDefeated);

        if (goodEndingPanel != null)
            goodEndingPanel.SetActive(false);

        if (badEndingPanel != null)
            badEndingPanel.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && Keyboard.current != null)
        {
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                OpenEndingPanel();
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            Debug.Log("Press E to interact with the final enemy!");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }

    void OpenEndingPanel()
    {
        Time.timeScale = 0f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (allEnemiesDefeated)
        {
            if (goodEndingPanel != null)
                goodEndingPanel.SetActive(true);

            Debug.Log("GOOD ENDING PANEL OPENED");
        }
        else
        {
            if (badEndingPanel != null)
                badEndingPanel.SetActive(true);

            Debug.Log("BAD ENDING PANEL OPENED");
        }
    }
}
