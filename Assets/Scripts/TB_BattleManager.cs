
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

    [Header("Enemy Forms")]
    public GameObject disguisedForm;
    public GameObject revealedForm;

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
    public TMP_Text successExplanationText;

    private Button senderAddressButton;

    private bool senderInspected;
    private bool linkInspected;
    private bool battleOver;

    private string currentEnemyId;
    private EnemyEmailData currentEmail;


    void Start()
    {
        currentEnemyId = GameSession.currentEnemyId;
        currentEmail = GameSession.currentEmailData;

        senderAddressButton = senderAddressText.GetComponent<Button>();

        // Connect button actions.
        inspectBtn.onClick.AddListener(Inspect);
        reportBtn.onClick.AddListener(Report);
        runBtn.onClick.AddListener(Run);
        linkBtn.onClick.AddListener(InspectLink);

        if (senderAddressButton != null)
        {
            senderAddressButton.onClick.AddListener(InspectSenderAddress);
        }
        else
        {
            Debug.LogError(
                "The sender address TMP object needs a Button component."
            );
        }

        // Restore previously discovered clues.
        senderInspected =
            GameSession.IsSenderInspected(currentEnemyId);

        linkInspected =
            GameSession.IsLinkInspected(currentEnemyId);

        // Restore the enemy's correct form.
        UpdateEnemyForm();

        // Restore clue colours.
        senderAddressText.color =
            senderInspected ? Color.red : Color.white;

        linkTxt.color =
            linkInspected ? Color.red : Color.white;

        if (successPanel != null)
            successPanel.SetActive(false);

        LoadEnemyEmail();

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

        GameSession.InspectSender(currentEnemyId);

        senderAddressText.color = Color.red;

        RevealEnemy();

        battleMessage.text =
            "SUSPICIOUS SENDER! This email address may not belong " +
            "to the organisation it claims to represent.";

        UpdateButtons();
        CheckInvestigation();
    }

    public void InspectLink()
    {
        if (linkInspected || battleOver) return;

        linkInspected = true;

        GameSession.InspectLink(currentEnemyId);

        linkTxt.color = Color.red;

        RevealEnemy();

        battleMessage.text =
            "SUSPICIOUS LINK! This link may lead to a fraudulent website.";

        UpdateButtons();
        CheckInvestigation();
    }

    void RevealEnemy()
    {
        GameSession.revealedEnemyIds.Add(currentEnemyId);

        UpdateEnemyForm();
    }

    void UpdateEnemyForm()
    {
        bool isRevealed =
            GameSession.IsEnemyRevealed(currentEnemyId);

        if (disguisedForm != null)
            disguisedForm.SetActive(!isRevealed);

        if (revealedForm != null)
            revealedForm.SetActive(isRevealed);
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

            GameSession.DefeatEnemy(currentEnemyId);

            if (currentEmail != null)
            {
                if (successHeadingText != null)
                    successHeadingText.text = currentEmail.successHeading;

                if (successExplanationText != null)
                    successExplanationText.text =
                        currentEmail.educationalExplanation;
            }

            if (successPanel != null)
                successPanel.SetActive(true);

            UpdateButtons();

            if (emailPanel != null)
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

    void UpdateButtons()
    {
        inspectBtn.interactable = !battleOver;

        reportBtn.interactable =
            !battleOver && senderInspected && linkInspected;

        runBtn.interactable = !battleOver;

        linkBtn.interactable =
            !battleOver && !linkInspected;

        if (senderAddressButton != null)
        {
            senderAddressButton.interactable =
                !battleOver && !senderInspected;
        }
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
