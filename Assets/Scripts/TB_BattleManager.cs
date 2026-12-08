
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

    [Header("Mouse Tutorial")]
    public bool isMouseTutorial = false;
    public Button nextDialogueBtn;
    public GameObject wiseMouseEmailPanel;
    public Button wiseMouseCloseBtn;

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

    private int mouseIntroStep = 0;

    private string currentEnemyId;
    private EnemyEmailData currentEmail;

    void Start()
    {
        currentEnemyId = GameSession.currentEnemyId;
        currentEmail = GameSession.currentEmailData;

        senderAddressButton = senderAddressText.GetComponent<Button>();

        // Connect gameplay buttons.
        inspectBtn.onClick.AddListener(Inspect);
        reportBtn.onClick.AddListener(Report);
        runBtn.onClick.AddListener(Run);
        linkBtn.onClick.AddListener(InspectLink);

        // Connect tutorial dialogue button.
        if (nextDialogueBtn != null)
            nextDialogueBtn.onClick.AddListener(AdvanceMouseIntro);

        if (senderAddressButton != null)
            senderAddressButton.onClick.AddListener(InspectSenderAddress);
        else
            Debug.LogError("Sender address needs a Button component.");

        // Restore previously discovered clues.
        senderInspected =
            GameSession.IsSenderInspected(currentEnemyId);

        linkInspected =
            GameSession.IsLinkInspected(currentEnemyId);

        UpdateEnemyForm();

        senderAddressText.color =
            senderInspected ? Color.red : Color.white;

        linkTxt.color =
            linkInspected ? Color.red : Color.white;

        if (successPanel != null)
            successPanel.SetActive(false);

        LoadEnemyEmail();

        if (isMouseTutorial)
        {
            StartMouseTutorial();
        }
        else
        {
            if (wiseMouseEmailPanel != null)
                wiseMouseEmailPanel.SetActive(false);

            if (nextDialogueBtn != null)
                nextDialogueBtn.gameObject.SetActive(false);

            if (emailPanel != null)
                emailPanel.SetActive(false);

            battleMessage.text =
                "A suspicious email has arrived! Investigate it carefully.";

            UpdateButtons();
        }
    }

    // -------------------------
    // MOUSE TUTORIAL
    // -------------------------

    void StartMouseTutorial()
    {
        mouseIntroStep = 0;

        // Neither email panel is shown during the introduction.
        if (emailPanel != null)
            emailPanel.SetActive(false);

        if (wiseMouseEmailPanel != null)
            wiseMouseEmailPanel.SetActive(false);

        if (nextDialogueBtn != null)
            nextDialogueBtn.gameObject.SetActive(true);

        inspectBtn.interactable = false;
        reportBtn.interactable = false;
        runBtn.interactable = true;
        linkBtn.interactable = false;

        if (senderAddressButton != null)
            senderAddressButton.interactable = false;

        battleMessage.text =
            "Welcome to the inbox! You might be wondering why " +
            "everything around here is made of paper. Well, every " +
            "message that enters this inbox takes shape. Some are " +
            "carefully folded, some are disguised, and some are " +
            "nothing but unwanted clutter.";
    }

    void AdvanceMouseIntro()
    {
        if (!isMouseTutorial)
            return;

        mouseIntroStep++;

        if (mouseIntroStep == 1)
        {
            battleMessage.text =
                "Not every message deserves your attention. Some are " +
                "genuine, while others pretend to be something they're " +
                "not. Learning to tell them apart is an important skill. " +
                "Always look carefully before you trust what you see!";
        }
        else if (mouseIntroStep == 2)
        {
            battleMessage.text =
                "Let's put that to the test! I've received an email " +
                "that needs investigating. Click Inspect to open it, " +
                "and we'll figure out whether it's genuine or a trick.";

            if (nextDialogueBtn != null)
                nextDialogueBtn.gameObject.SetActive(false);

            inspectBtn.interactable = true;
            runBtn.interactable = true;
        }
    }

    // -------------------------
    // EMAIL
    // -------------------------

    void LoadEnemyEmail()
    {
        if (currentEmail == null)
        {
            Debug.LogError(
                "No enemy email data was received! Check the BattleTrigger email data."
            );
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

        if (isMouseTutorial)
        {
            battleMessage.text =
                "Take your time and examine the email carefully. " +
                "Pay attention to the sender and the link.";
        }
    }

    // -------------------------
    // INVESTIGATION
    // -------------------------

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
        GameSession.RevealEnemy(currentEnemyId);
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

    // -------------------------
    // REPORT
    // -------------------------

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

    // -------------------------
    // RUN / BUTTONS
    // -------------------------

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
        if (emailPanel != null)
            emailPanel.SetActive(true);
    }

    public void CloseEmail()
    {
        if (emailPanel != null)
            emailPanel.SetActive(false);
    }

    public void ContinueAfterReport()
    {
        SceneManager.LoadScene(GameSession.returnSceneName);
    }
}
