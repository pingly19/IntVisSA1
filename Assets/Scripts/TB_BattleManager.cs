
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BattleManager : MonoBehaviour
{
    [Header("Battle Buttons")]
    public Button inspectBtn;
    public Button verifyBtn;
    public Button reportBtn;
    public Button runBtn;

    public GameObject emailPanel;

    [Header("Email UI")]
    public TMP_Text senderAddressText;
    public TMP_Text senderTxt;
    public TMP_Text subjectTxt;
    public TMP_Text bodyTxt;
    

    [Header("Email Content")]
    [TextArea(2, 4)]

    public string senderEmail = "CloudBox Support <support@cloudbox-security.com>";

    public string emailSubject = "URGENT: Your account will be suspended!";

    [TextArea(8, 15)]
    public string emailBody =
        "Hello,\n\n" +
        "Your CloudBox account has been temporarily restricted due to unusual activity.\n\n" +
        "To restore access, you must verify your account within 24 hours. " +
        "Failure to do so will result in permanent suspension.\n\n" +
        "Verify your account here:\n" +
        "https://cloudbox-verify.com/login\n\n" +
        "Regards,\n" +
        "CloudBox Security Team";

    [Header("Battle Text")]
    public TMP_Text battleMessage;
    public TMP_Text playerHealthText;
    public TMP_Text enemyHealthText;

    [Header("Health")]
    public int playerHP = 100;
    public int enemyHP = 100;

    private bool senderInspected = false;
    private bool claimVerified = false;
    private bool battleOver = false;

    void Start()
    {
        inspectBtn.onClick.AddListener(Inspect);
        verifyBtn.onClick.AddListener(Verify);
        reportBtn.onClick.AddListener(Report);
        runBtn.onClick.AddListener(TrustEmail);

        senderAddressText.color = Color.white;

        senderAddressText.GetComponent<Button>().onClick.AddListener(InspectSenderAddress);

        UpdateHealth();

        battleMessage.text =
            "A suspicious email has arrived! Investigate it carefully.";

        UpdateButtons();
    }

    void Inspect()
    {
        if (battleOver) return;

        OpenEmail();
    }
    void Verify()
    {
        if (battleOver || claimVerified) return;

        claimVerified = true;
        enemyHP -= 40;

        battleMessage.text =
            "CLAIM VERIFIED! You checked your account using the " +
            "official CloudBox website. There is no suspension notice! " +
            "The email is impersonating a legitimate service.";

        UpdateHealth();
        UpdateButtons();

        CheckInvestigation();
    }

    void Report()
    {
        if (battleOver) return;

        if (senderInspected && claimVerified)
        {
            enemyHP = 0;
            battleOver = true;

            battleMessage.text =
                "PHISHING EXPOSED! You identified the suspicious sender " +
                "and independently verified the claim. " +
                "The email has been successfully reported!";

            UpdateHealth();
            UpdateButtons();
        }
        else
        {
            battleMessage.text =
                "You haven't gathered enough evidence yet! " +
                "Inspect the sender and verify the claim first.";
        }
    }

    void TrustEmail()
    {
        if (battleOver) return;

        playerHP -= 25;
        playerHP = Mathf.Max(playerHP, 0);

        battleMessage.text =
            "YOU FELL FOR THE TRAP! The phishing email exploited " +
            "your trust. You lost 25 HP.";

        UpdateHealth();

        if (playerHP <= 0)
        {
            battleOver = true;
            battleMessage.text =
                "GAME OVER! The phishing attack succeeded.";
        }

        UpdateButtons();
    }

    
    void CheckInvestigation()
    {
        if (senderInspected && claimVerified)
        {
            battleMessage.text =
                "Both clues discovered! You identified the suspicious " +
                "sender and verified the false account suspension claim. " +
                "You can now REPORT the email!";
        }
    }

    void UpdateHealth()
    {
        playerHealthText.text =
            "PLAYER HP: " + playerHP + " / 100";

        enemyHealthText.text = "PHISHING THREAT: " + enemyHP + " / 100";
    }

    void UpdateButtons()
    {
        inspectBtn.interactable = !battleOver;

        verifyBtn.interactable = !battleOver && !claimVerified;

        reportBtn.interactable = !battleOver;
        runBtn.interactable = !battleOver;
    }


   public void OpenEmail()
    {
        senderTxt.text = "From: CloudBox Support";

        senderAddressText.text =
            "support@cloudb0x-security.com";

        subjectTxt.text = emailSubject;
        bodyTxt.text = emailBody;

        emailPanel.SetActive(true);
    }


    public void CloseEmail()
    {
        emailPanel.SetActive(false);
    }

    public void InspectSenderAddress()
    {
        if (senderInspected || battleOver) return;

        senderInspected = true;

        senderAddressText.color = Color.red;

        battleMessage.text =
            "SUSPICIOUS SENDER! The email address uses cloudb0x " +
            "instead of cloudbox. Notice the zero replacing the letter O!";

        enemyHP -= 40;

        UpdateHealth();
        UpdateButtons();
        CheckInvestigation();
    }
    
}
