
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

        inspectBtn.onClick.AddListener(Inspect);
        reportBtn.onClick.AddListener(Report);
        runBtn.onClick.AddListener(Run);
        linkBtn.onClick.AddListener(InspectLink);

        if (nextDialogueBtn != null)
        {
            nextDialogueBtn.onClick.AddListener(AdvanceMouseIntro);
        }

        if (senderAddressButton != null)
        {
            senderAddressButton.onClick.AddListener(InspectSenderAddress);
        }
        else
        {
            Debug.LogError("Sender address needs a Button component.");
        }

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
            if (nextDialogueBtn != null)
                nextDialogueBtn.gameObject.SetActive(false);

            battleMessage.text =
                "A suspicious email has arrived! Investigate it carefully.";

            UpdateButtons();
        }
    }

    void StartMouseTutorial()
    {
        mouseIntroStep = 0;

        if (emailPanel != null)
            emailPanel.SetActive(false);

        if (nextDialogueBtn != null)
            nextDialogueBtn.gameObject.SetActive(true);

        inspectBtn.interactable = false;
        reportBtn.interactable = false;
        runBtn.interactable = false;
        linkBtn.interactable = false;

        if (senderAddressButton != null)
            senderAddressButton.interactable = false;

        battleMessage.text =
            "You might be wondering why everything around here is made of paper. " +
            "Well, every message that enters this inbox takes shape. " +
            "Some are carefully folded, some are disguised, and some are nothing " +
            "but unwanted clutter. Your job is to figure out which is which.";
    }

    void AdvanceMouseIntro()
    {
        if (!isMouseTutorial || mouseIntroStep != 0)
            return;

        mouseIntroStep = 1;

        battleMessage.text =
            "Let's put that knowledge to the test! I've sent you an email. " +
            "Click Inspect to open it, and we'll investigate it together.";

        if (nextDialogueBtn != null)
            nextDialogueBtn.gameObject.SetActive(false);

        inspectBtn.interactable = true;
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

        if (isMouseTutorial)
        {
            inspectBtn.interactable = false;

            battleMessage.text =
                "Good! Now let's learn how to investigate this email. " +
                "We'll look at it together.";
        }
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
