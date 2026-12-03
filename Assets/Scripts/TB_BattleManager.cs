
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class BattleManager : MonoBehaviour
{
    [Header("Battle Buttons")]
    public Button inspectBtn;
    public Button reportBtn;
    public Button runBtn;
    public Button linkBtn;

    public GameObject emailPanel;
    public GameObject successPanel;

    [Header("Email UI")]
    public TMP_Text senderAddressText;
    public TMP_Text senderTxt;
    public TMP_Text subjectTxt;
    public TMP_Text bodyTxt;
    public TMP_Text linkTxt;
    public TMP_Text regardsTxt;

    [Header("Battle Text")]
    public TMP_Text battleMessage;
    public TMP_Text playerHealthText;
    public TMP_Text enemyHealthText;
    public TMP_Text successExplanationText;

    [Header("Health")]
    public int playerHP = 100;
    public int enemyHP = 100;

    private bool senderInspected = false;
    private bool linkInspected = false;
    private bool battleOver = false;

    void Start()
    {
        inspectBtn.onClick.AddListener(Inspect);
        reportBtn.onClick.AddListener(Report);
        runBtn.onClick.AddListener(Run);

        linkBtn.onClick.RemoveListener(InspectLink);
        linkBtn.onClick.AddListener(InspectLink);

        senderAddressText.color = Color.white;
        linkTxt.color = Color.white;

        senderAddressText.GetComponent<Button>()
            .onClick.AddListener(InspectSenderAddress);

        // Load the email belonging to the selected enemy.
        LoadEnemyEmail();

        UpdateHealth();

        battleMessage.text =
            "A suspicious email has arrived! Investigate it carefully.";

        UpdateButtons();
    }

    void LoadEnemyEmail()
    {
        EnemyEmailData data = GameSession.currentEmailData;

        if (data == null)
        {
            Debug.LogError("No enemy email data was received!");
            return;
        }

        senderTxt.text = "From: " + data.senderName;
        senderAddressText.text = data.senderAddress;
        subjectTxt.text = data.subject;
        bodyTxt.text = data.body;
        linkTxt.text = data.linkText;
        regardsTxt.text = data.regards;
    }

    void Inspect()
    {
        if (battleOver) return;

        OpenEmail();
    }

    void InspectSenderAddress()
    {
        if (senderInspected || battleOver) return;

        senderInspected = true;
        senderAddressText.color = Color.red;

        enemyHP = Mathf.Max(0, enemyHP - 50);

        battleMessage.text =
            "SUSPICIOUS SENDER! This email address may not belong " +
            "to the organisation it claims to represent.";

        UpdateHealth();
        UpdateButtons();
        CheckInvestigation();
    }

    public void InspectLink()
    {
        if (linkInspected || battleOver) return;

        linkInspected = true;
        linkTxt.color = Color.red;

        enemyHP = Mathf.Max(0, enemyHP - 50);

        battleMessage.text =
            "SUSPICIOUS LINK! This link may lead to a fraudulent website.";

        UpdateHealth();
        UpdateButtons();
        CheckInvestigation();
    }

    void CheckInvestigation()
    {
        if (senderInspected && linkInspected)
        {
            battleMessage.text =
                "BOTH CLUES DISCOVERED! You identified the suspicious " +
                "sender and fraudulent link. You can now REPORT the email!";
        }
    }

    void Report()
    {
        if (battleOver) return;

        if (senderInspected && linkInspected)
        {
            battleOver = true;

            // Defeat only the current enemy.
            GameSession.DefeatEnemy(GameSession.currentEnemyId);

            // Display the enemy-specific educational information.
            if (successExplanationText != null &&
                GameSession.currentEmailData != null)
            {
                successExplanationText.text =
                    GameSession.currentEmailData.educationalExplanation;
            }

            successPanel.SetActive(true);

            UpdateButtons();
            emailPanel.SetActive(false);
        }
        else
        {
            battleMessage.text =
                "NOT ENOUGH EVIDENCE! Investigate both " +
                "the sender and the suspicious link first.";
        }
    }

    void Run()
    {
        if (battleOver) return;

        // No defeat is recorded.
        // The enemy will remain in the exploration scene.
        SceneManager.LoadScene(GameSession.returnSceneName);
    }

    void UpdateHealth()
    {
        playerHealthText.text =
            "PLAYER HP: " + playerHP + " / 100";

        enemyHealthText.text =
            "PHISHING THREAT: " + enemyHP + " / 100";
    }

    void UpdateButtons()
    {
        inspectBtn.interactable = !battleOver;

        reportBtn.interactable =
            !battleOver && senderInspected && linkInspected;

        runBtn.interactable = !battleOver;

        linkBtn.interactable =
            !battleOver && !linkInspected;

        senderAddressText.GetComponent<Button>().interactable =
            !battleOver && !senderInspected;
    }

    public void OpenEmail()
    {
        emailPanel.SetActive(true);
    }

    public void CloseEmail()
    {
        emailPanel.SetActive(false);
    }

    public void ContinueAfterReport()
    {
        SceneManager.LoadScene(GameSession.returnSceneName);
    }
}
