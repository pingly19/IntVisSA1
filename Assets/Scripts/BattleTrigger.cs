
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class BattleTrigger : MonoBehaviour
{
    private bool playerInRange = false;
    private Transform player;

    [Header("Battle Settings")]
    public string battleSceneName = "TB Arena - ShauryaP";

    [Header("Enemy Identity")]
    public string enemyId = "cloudbox_01";

    [Header("Email Information")]
    public EnemyEmailData emailData = new EnemyEmailData();

     [Header("Enemy Forms")]
    public GameObject disguisedForm;
    public GameObject revealedForm;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip squeakSound;

    void Start()
    {
        if (GameSession.IsEnemyDefeated(enemyId))
        {
            Destroy(gameObject);
            return;
        }

        bool isRevealed = GameSession.IsEnemyRevealed(enemyId);

        if (disguisedForm != null)
            disguisedForm.SetActive(!isRevealed);

        if (revealedForm != null)
            revealedForm.SetActive(isRevealed);
    }

    void Update()
    {
        if (playerInRange && Keyboard.current != null)
        {
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                if (audioSource != null && squeakSound != null && !audioSource.isPlaying)
                audioSource.PlayOneShot(squeakSound);
                EnterBattle();
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            player = other.transform;

            Debug.Log("Press E to battle!");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            player = null;

            Debug.Log("You left the enemy.");
        }
    }

    void EnterBattle()
    {
        if (player == null) return;

        GameSession.returnSceneName =
            SceneManager.GetActiveScene().name;

        GameSession.playerPosition = player.position;
        GameSession.playerRotation = player.rotation;

        GameSession.currentEnemyId = enemyId;
        GameSession.currentEmailData = emailData;

        Debug.Log("Entering battle with " + enemyId);

        SceneManager.LoadScene(battleSceneName);
    }
}
