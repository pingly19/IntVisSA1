using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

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
    public Button mouseSenderAddressButton;
    public Button mouseTestButton;

    [Header("Panels")]
    public GameObject emailPanel;
    public GameObject successPanel;

    [Header("Enemy Forms")]
    public GameObject disguisedForm;
    public GameObject revealedForm;

    [Header("Arena Enemy Models")]
    public GameObject mouseEnemyContainer;
    public GameObject craneEnemyContainer;
    public GameObject foxEnemyContainer;
    public GameObject craneDisguisedForm;
    public GameObject craneRevealedForm;
    public GameObject foxDisguisedForm;
    public GameObject foxRevealedForm;

    [Header("Email UI")]
    public TMP_Text senderAddressText;
    public TMP_Text senderTxt;
    public TMP_Text subjectTxt;
    public TMP_Text bodyTxt;
    public TMP_Text linkTxt;
    public TMP_Text regardsTxt;

    [Header("Wise Mouse Email UI")]
    public TMP_Text mouseSenderTxt;
    public TMP_Text mouseSubjectTxt;
    public TMP_Text mouseBodyTxt;
    public TMP_Text mouseRegardsTxt;

    public TMP_Text successHeadingText;

   [Header("Crane Email UI")]
    public GameObject craneEmailPanel;
    public TMP_Text craneSenderText;
    public TMP_Text craneSenderAddressText;
    public TMP_Text craneSubjectText;
    public TMP_Text craneBodyText;
    public TMP_Text craneRegardsText;
    public TMP_Text craneUnsubscribeText;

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
    private bool isCraneEncounter;

    //Audio Elements
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip revealSound;
    private bool wasRevealed = false;

    [SerializeField] private AudioSource mouseAudio;
    [SerializeField] private AudioClip squeakSound;    

    void Start()
    {
        currentEnemyId = GameSession.currentEnemyId;
        currentEmail = GameSession.currentEmailData;
        audioSource.PlayOneShot(squeakSound);
        // Allow the battle scene to be tested directly.
        if (string.IsNullOrEmpty(currentEnemyId))
        {
            currentEnemyId = isMouseTutorial
                ? "wise_mouse_tutorial_01"
                : "test_enemy";
        }

        // Automatically enable tutorial mode only for the Wise Mouse encounter.
        isMouseTutorial = currentEnemyId == "wise_mouse_tutorial_01";
        isCraneEncounter = currentEnemyId == "crane_spam_01";

        SetArenaEnemyModel();

        if (currentEmail == null)
        {
            currentEmail = new EnemyEmailData();

            if (isMouseTutorial)
            {
                currentEmail.senderName = "The Wise Mouse";
                currentEmail.senderAddress =
                    "thewisemouse@omnipresent.com (Hover over me and click!)";
                currentEmail.subject = "How to inspect an email";
                currentEmail.body =
                    "Hey there, little investigator!\n\n" +
                    "Before you report an email, you need to know how to inspect it properly.\n" +
                    "Move your cursor around the email and pay close attention. " +
                    "Some suspicious elements will change colour when you hover over them. " +
                    "Click on these elements to investigate them and uncover what's hiding beneath the surface.\n\n" +
                    "Here's an example:";
                currentEmail.linkText = "Hover over me and click!";
                currentEmail.regards =
                    "Good luck,\nWise Mouse\n\n" +
                    "Once you've investigated everything suspicious, the REPORT button will become available.\n" +
                    "Remember, you haven't dealt with an email until you've actually reported it!";
                currentEmail.successHeading = "Tutorial";
                currentEmail.educationalExplanation =
                    "Good luck on your sorting journey, the path is difficult.";
            }
        }

        if (!isMouseTutorial)
        {
            if (isCraneEncounter)
            {
                if (craneSubjectText != null)
                    senderAddressButton =
                        craneSubjectText.GetComponent<Button>();

                if (craneUnsubscribeText != null)
                    linkBtn =
                        craneUnsubscribeText.GetComponent<Button>();
            }
            else if (senderAddressText != null)
            {
                senderAddressButton =
                    senderAddressText.GetComponent<Button>();
            }
        }

        // Connect gameplay buttons.
        if (inspectBtn != null)
            inspectBtn.onClick.AddListener(Inspect);

        if (reportBtn != null)
            reportBtn.onClick.AddListener(Report);

        if (runBtn != null)
            runBtn.onClick.AddListener(Run);

        if (!isMouseTutorial && linkBtn != null)
            linkBtn.onClick.AddListener(InspectLink);

        // Connect tutorial buttons.
        if (nextDialogueBtn != null)
            nextDialogueBtn.onClick.AddListener(AdvanceMouseIntro);

        if (wiseMouseCloseBtn != null)
            wiseMouseCloseBtn.onClick.AddListener(CloseEmail);

        if (mouseSenderAddressButton != null)
            mouseSenderAddressButton.onClick.AddListener(InspectMouseSender);

        if (mouseTestButton != null)
            mouseTestButton.onClick.AddListener(InspectMouseLink);

        if (senderAddressButton != null)
            senderAddressButton.onClick.AddListener(InspectSenderAddress);
        else if (!isMouseTutorial)
            Debug.LogError("Sender address needs a Button component.");

        // Restore previously discovered clues.
        if (isMouseTutorial)
        {
            senderInspected = false;
            linkInspected = false;
        }
        else
        {
            senderInspected =
                GameSession.IsSenderInspected(currentEnemyId);

            linkInspected =
                GameSession.IsLinkInspected(currentEnemyId);
        }

        UpdateEnemyForm();

        TMP_Text senderClueText = isCraneEncounter
            ? craneSubjectText
            : senderAddressText;

        TMP_Text linkClueText = isCraneEncounter
            ? craneUnsubscribeText
            : linkTxt;

        if (senderClueText != null)
            senderClueText.color =
                senderInspected ? Color.red : Color.white;

        if (linkClueText != null)
            linkClueText.color =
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

            if (craneEmailPanel != null)
                craneEmailPanel.SetActive(false);

            if (battleMessage != null)
                battleMessage.text =
                    "A suspicious email has arrived! Investigate it carefully.";

            UpdateButtons();
        }
    }

    void Update()
    {   
        if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                if (audioSource != null && squeakSound != null && !audioSource.isPlaying)
                audioSource.PlayOneShot(squeakSound);
            }

    }

    void SetArenaEnemyModel()
    {
        // Hide all enemy containers before selecting the current encounter.
        if (mouseEnemyContainer != null)
            mouseEnemyContainer.SetActive(false);

        if (craneEnemyContainer != null)
            craneEnemyContainer.SetActive(false);

        if (foxEnemyContainer != null)
            foxEnemyContainer.SetActive(false);

        // Wise Mouse keeps the same model throughout the tutorial.
        if (isMouseTutorial)
        {
            if (mouseEnemyContainer != null)
                mouseEnemyContainer.SetActive(true);

            disguisedForm = null;
            revealedForm = null;
        }
        else if (isCraneEncounter)
        {
            if (craneEnemyContainer != null)
                craneEnemyContainer.SetActive(true);

            disguisedForm = craneDisguisedForm;
            revealedForm = craneRevealedForm;
        }
        else if (currentEnemyId == "Fox")
        {
            if (foxEnemyContainer != null)
                foxEnemyContainer.SetActive(true);

            disguisedForm = foxDisguisedForm;
            revealedForm = foxRevealedForm;
        }
        else
        {
            Debug.LogWarning(
                "No arena enemy model is configured for enemy ID: " + currentEnemyId
            );
        }
    }

    // -------------------------
    // MOUSE TUTORIAL
    // -------------------------

    void StartMouseTutorial()
    {
        mouseIntroStep = 0;

        if (emailPanel != null)
            emailPanel.SetActive(false);

        if (wiseMouseEmailPanel != null)
            wiseMouseEmailPanel.SetActive(false);

        if (nextDialogueBtn != null)
            nextDialogueBtn.gameObject.SetActive(true);

        if (inspectBtn != null)
            inspectBtn.interactable = false;

        if (reportBtn != null)
        {
            reportBtn.interactable = false;
            reportBtn.gameObject.SetActive(false);
        }

        if (runBtn != null)
            runBtn.interactable = true;

        if (mouseSenderAddressButton != null)
        {
            mouseSenderAddressButton.interactable = false;

            TMP_Text text =
                mouseSenderAddressButton.GetComponent<TMP_Text>();

            if (text != null)
                text.color = Color.white;
        }

        if (mouseTestButton != null)
        {
            mouseTestButton.interactable = false;

            TMP_Text text =
                mouseTestButton.GetComponent<TMP_Text>();

            if (text != null)
                text.color = Color.white;
        }

        if (battleMessage != null)
        {
            battleMessage.text =
                "Welcome to the inbox! You might be wondering why " +
                "everything around here is made of paper. Well, every " +
                "message that enters this inbox takes shape. Some are " +
                "carefully folded, some are disguised, and some are " +
                "nothing but unwanted clutter.";
        }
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

            if (inspectBtn != null)
                inspectBtn.interactable = true;

            if (runBtn != null)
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
            Debug.LogError("Email data could not be loaded.");
            return;
        }

        if (isMouseTutorial)
        {
            if (mouseSenderTxt != null)
            {
                string name = currentEmail.senderName;

                if (name.StartsWith("From: "))
                    mouseSenderTxt.text = name;
                else
                    mouseSenderTxt.text = "From: " + name;
            }

            if (mouseSenderAddressButton != null)
            {
                TMP_Text addressText =
                    mouseSenderAddressButton.GetComponent<TMP_Text>();

                if (addressText != null)
                    addressText.text = currentEmail.senderAddress;
            }

            if (mouseSubjectTxt != null)
                mouseSubjectTxt.text = currentEmail.subject;

            if (mouseBodyTxt != null)
                mouseBodyTxt.text = currentEmail.body;

            if (mouseTestButton != null)
            {
                TMP_Text linkText =
                    mouseTestButton.GetComponent<TMP_Text>();

                if (linkText != null)
                    linkText.text = currentEmail.linkText;
            }

            if (mouseRegardsTxt != null)
                mouseRegardsTxt.text = currentEmail.regards;
        }
        else if (isCraneEncounter)
        {
            if (craneSenderText != null)
            {
                string name = currentEmail.senderName;

                craneSenderText.text = name.StartsWith("From: ")
                    ? name
                    : "From: " + name;
            }

            if (craneSenderAddressText != null)
                craneSenderAddressText.text = currentEmail.senderAddress;

            // Crane uses the sender-address UI object to display the subject.
            if (craneSubjectText != null)
                craneSubjectText.text = currentEmail.subject;

            if (craneBodyText != null)
                craneBodyText.text = currentEmail.body;

            // Crane uses the link UI object for its unsubscribe option.
            if (craneUnsubscribeText != null)
                craneUnsubscribeText.text = currentEmail.linkText;

            if (craneRegardsText != null)
                craneRegardsText.text = currentEmail.regards;
        }
        else
        {
            if (senderTxt != null)
            {
                string name = currentEmail.senderName;

                if (name.StartsWith("From: "))
                    senderTxt.text = name;
                else
                    senderTxt.text = "From: " + name;
            }

            if (senderAddressText != null)
                senderAddressText.text = currentEmail.senderAddress;

            if (subjectTxt != null)
                subjectTxt.text = currentEmail.subject;

            if (bodyTxt != null)
                bodyTxt.text = currentEmail.body;

            if (linkTxt != null)
                linkTxt.text = currentEmail.linkText;

            if (regardsTxt != null)
                regardsTxt.text = currentEmail.regards;
        }
    }

    void Inspect()
    {
        if (battleOver)
            return;

        OpenEmail();

        if (isMouseTutorial)
        {
            battleMessage.text =
                "Take your time and examine the email carefully. " +
                "Pay attention to the sender and the link.";
        }

        UpdateButtons();
    }

    // -------------------------
    // INVESTIGATION
    // -------------------------

    void InspectSenderAddress()
    {
        if (isMouseTutorial || senderInspected || battleOver)
            return;

        senderInspected = true;

        GameSession.InspectSender(currentEnemyId);

        TMP_Text inspectedText = isCraneEncounter
            ? craneSubjectText
            : senderAddressText;

        if (inspectedText != null)
            inspectedText.color = Color.red;

        RevealEnemy();

        battleMessage.text = isCraneEncounter
            ? "SUSPICIOUS SUBJECT! This promotional subject uses exaggerated claims to grab your attention."
            : "SUSPICIOUS SENDER! This email address may not belong to the organisation it claims to represent.";

        UpdateButtons();
        CheckInvestigation();
    }

    void InspectMouseSender()
    {
        if (!isMouseTutorial || senderInspected || battleOver)
            return;

        senderInspected = true;

        TMP_Text text =
            mouseSenderAddressButton.GetComponent<TMP_Text>();

        if (text != null)
            text.color = Color.red;

        CheckInvestigation();
        UpdateButtons();
    }

    void InspectMouseLink()
    {
        if (!isMouseTutorial || linkInspected || battleOver)
            return;

        linkInspected = true;

        TMP_Text text =
            mouseTestButton.GetComponent<TMP_Text>();

        if (text != null)
            text.color = Color.red;

        CheckInvestigation();
        UpdateButtons();
    }

    public void InspectLink()
    {
        if (isMouseTutorial || linkInspected || battleOver)
            return;

        linkInspected = true;

        GameSession.InspectLink(currentEnemyId);

        TMP_Text inspectedText = isCraneEncounter
            ? craneUnsubscribeText
            : linkTxt;

        if (inspectedText != null)
            inspectedText.color = Color.red;

        RevealEnemy();

        battleMessage.text = isCraneEncounter
            ? "UNSUBSCRIBE OPTION FOUND! You've located the option to stop receiving these promotional emails."
            : "SUSPICIOUS LINK! This link may lead to a fraudulent website.";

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

            // Play sound only when the enemy changes from hidden to revealed
        if (isRevealed && !wasRevealed && audioSource != null && revealSound != null)
            audioSource.PlayOneShot(revealSound);

        wasRevealed = isRevealed;
    }

    void CheckInvestigation()
    {
        if (senderInspected && linkInspected)
        {
            if (isMouseTutorial)
            {
                battleMessage.text =
                    "NICE! You've identified both suspicious elements! " +
                    "Now let's report this email.";

                // Keep the Wise Mouse email open.
                // It closes when Report is pressed.
            }
            else
            {
                battleMessage.text =
                    "BOTH CLUES DISCOVERED! You identified the suspicious " +
                    "sender and fraudulent link. You can now REPORT the email!";
            }
        }
    }

    // -------------------------
    // REPORT
    // -------------------------

    void Report()
    {
        if (battleOver)
            return;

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

            if (wiseMouseEmailPanel != null)
                wiseMouseEmailPanel.SetActive(false);

            if (emailPanel != null)
                emailPanel.SetActive(false);

            if (craneEmailPanel != null)
                craneEmailPanel.SetActive(false);

            if (successPanel != null)
                successPanel.SetActive(true);

            UpdateButtons();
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
        if (battleOver)
            return;

        ReturnToExploration();
    }

    void UpdateButtons()
    {
        if (inspectBtn != null)
            inspectBtn.interactable = !battleOver;

        if (reportBtn != null)
        {
            bool canReport =
                !battleOver && senderInspected && linkInspected;

            reportBtn.gameObject.SetActive(canReport);
            reportBtn.interactable = canReport;
        }

        if (runBtn != null)
            runBtn.interactable = !battleOver;

        if (isMouseTutorial)
        {
            bool emailIsOpen =
                wiseMouseEmailPanel != null &&
                wiseMouseEmailPanel.activeSelf;

            if (mouseSenderAddressButton != null)
                mouseSenderAddressButton.interactable =
                    emailIsOpen && !battleOver && !senderInspected;

            if (mouseTestButton != null)
                mouseTestButton.interactable =
                    emailIsOpen && !battleOver && !linkInspected;

            if (senderAddressButton != null)
                senderAddressButton.interactable = false;
        }
        else
        {
            if (linkBtn != null)
                linkBtn.interactable =
                    !battleOver && !linkInspected;

            if (senderAddressButton != null)
                senderAddressButton.interactable =
                    !battleOver && !senderInspected;
        }
    }

    public void OpenEmail()
    {
        if (isMouseTutorial)
        {
            if (emailPanel != null)
                emailPanel.SetActive(false);

            if (wiseMouseEmailPanel != null)
                wiseMouseEmailPanel.SetActive(true);
        }
        else if (isCraneEncounter)
        {
            if (emailPanel != null)
                emailPanel.SetActive(false);

            if (craneEmailPanel != null)
                craneEmailPanel.SetActive(true);
        }
        else
        {
            if (craneEmailPanel != null)
                craneEmailPanel.SetActive(false);

            if (emailPanel != null)
                emailPanel.SetActive(true);
        }
    }

    public void CloseEmail()
    {
        if (isMouseTutorial)
        {
            if (wiseMouseEmailPanel != null)
                wiseMouseEmailPanel.SetActive(false);
        }
        else if (isCraneEncounter)
        {
            if (craneEmailPanel != null)
                craneEmailPanel.SetActive(false);
        }
        else
        {
            if (emailPanel != null)
                emailPanel.SetActive(false);
        }

        UpdateButtons();
    }

    // The success panel's Continue button calls this.
    public void ContinueAfterReport()
    {
        ReturnToExploration();
    }

    void ReturnToExploration()
    {
        if (string.IsNullOrEmpty(GameSession.returnSceneName))
        {
            Debug.LogError(
                "Return scene is missing. Enter the battle through a BattleTrigger."
            );
            return;
        }

        SceneManager.LoadScene(GameSession.returnSceneName);
    }
}