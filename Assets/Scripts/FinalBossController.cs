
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

    [Header("Game UI Reference")]
    public GameUI gameUI;

    private bool playerInRange = false;
    private bool allEnemiesDefeated;
    private bool endingTriggered = false;

    void Start()
    {
        RefreshEnding();

        if (goodEndingPanel != null)
            goodEndingPanel.SetActive(false);

        if (badEndingPanel != null)
            badEndingPanel.SetActive(false);
    }

    void RefreshEnding()
    {
        allEnemiesDefeated =
            GameSession.AreAllEnemiesDefeated(requiredEnemyIds);

        Debug.Log("ALL ENEMIES DEFEATED: " + allEnemiesDefeated);

        if (goodEndingEnemy != null)
            goodEndingEnemy.SetActive(allEnemiesDefeated);

        if (badEndingEnemy != null)
            badEndingEnemy.SetActive(!allEnemiesDefeated);
    }

    void Update()
    {
        if (endingTriggered)
            return;

        if (gameUI != null && !gameUI.IsPlaying)
            return;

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

            RefreshEnding();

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
        RefreshEnding();

        if (gameUI != null)
        {
            if (allEnemiesDefeated)
            {
                if (gameUI.winMenu == null)
                {
                    Debug.LogWarning("WinMenu is not assigned.");
                    return;
                }

                gameUI.ShowWinScreen();
            }
            else
            {
                if (gameUI.loseMenu == null)
                {
                    Debug.LogWarning("LoseMenu is not assigned.");
                    return;
                }

                gameUI.ShowLoseScreen();
            }
        }
        else
        {
            // Preserve existing behaviour in other scenes
            GameObject panel = allEnemiesDefeated
                ? goodEndingPanel
                : badEndingPanel;

            if (panel == null)
            {
                Debug.LogWarning("Ending panel is not assigned.");
                return;
            }

            panel.SetActive(true);
        }

        endingTriggered = true;

        Debug.Log(allEnemiesDefeated
            ? "GOOD ENDING PANEL OPENED"
            : "BAD ENDING PANEL OPENED");
    }
}
