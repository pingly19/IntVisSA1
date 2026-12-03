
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

    [Header("Panels")]
    public GameObject emailPanel;
    public GameObject successPanel;

    [Header("Email UI")]
    public TMP_Text senderAddressText;
    public TMP_Text senderTxt;
    public TMP_Text subjectTxt;
    public TMP_Text bodyTxt;
    public TMP_Text linkTxt;
    public TMP_Text regardsTxt;
    public TMP_Text successHeadingText;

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

    private EnemyEmailData currentEmail;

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

        currentEmail = GameSession.currentEmailData;

        LoadEnemyEmail();

        if (successPanel != null)
            successPanel.SetActive(false);

        UpdateHealth();

        battleMessage.text =
            "A suspicious email has arrived! Investigate it carefully.";

        UpdateButtons();
    }

    void LoadEnemyEmail()
    {
        if (currentEmail == null)
        {
            Debug.LogError("No enemy email data was received!");
            return;
        }

        senderTxt.text = "From: " + currentEmail.senderName;
        senderAddressText.text = currentEmail.senderAddress;
        subjectTxt.text = currentEmail.subject;
        bodyTxt.text = currentEmail.body;
        linkTxt.text = currentEmail.linkText;
        regardsTxt.text = currentEmail.regards;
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

            GameSession.DefeatEnemy(GameSession.currentEnemyId);

            EnemyEmailData data = GameSession.currentEmailData;

            if (data != null)
            {
                if (successHeadingText != null)
                {
                    successHeadingText.text = data.successHeading;
                }

                if (successExplanationText != null)
                {
                    successExplanationText.text =
                        data.educationalExplanation;
                }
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

        SceneManager.LoadScene(GameSession.returnSceneName);
    }

    void UpdateHealth()
    {
        playerHealthText.text =
            "PLAYER HP: " + playerHP + " / 100";

        string threatLabel = "PHISHING THREAT";

        if (currentEmail != null &&
            !string.IsNullOrWhiteSpace(currentEmail.threatName))
        {
            threatLabel = currentEmail.threatName;
        }

        enemyHealthText.text =
            threatLabel + ": " + enemyHP + " / 100";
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
