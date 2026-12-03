
using UnityEngine;

[System.Serializable]
public class EnemyEmailData
{
    [Header("Sender")]
    public string senderName = "CloudBox Support";
    public string senderAddress = "support@cloudb0x-security.com";

    [Header("Email")]
    public string subject = "URGENT: Your account will be suspended!";

    [TextArea(5, 10)]
    public string body =
        "Your CloudBox account has been temporarily restricted due to unusual activity.\n\n" +
        "To restore access, you must verify your account within 24 hours. " +
        "Failure to do so will result in permanent suspension.";

    [TextArea(2, 4)]
    public string linkText =
        "Verify your account here:\nhttps://cloudbox-verify.com/login";

    [TextArea(2, 4)]
    public string regards = "Regards,\nCloudBox Security Team";


    [TextArea(2, 4)]
    public string educationalExplanation =
        "The sender address imitates a legitimate organisation, while the verification link leads to an unrelated domain.\n\n" +
        "Always check the sender and access services through their official websites.";

    [Header("Success Panel")]
    public string threatName = "PHISHING SCAM";
    public string successHeading = "PHISHING SCAM IDENTIFIED!";
}
