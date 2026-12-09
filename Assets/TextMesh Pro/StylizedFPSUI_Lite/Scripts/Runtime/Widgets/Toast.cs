using TMPro;
using UnityEngine;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>Short notification that removes itself after Duration seconds.</summary>
    public class Toast : UIUserWidget
    {
        [SerializeField] private string message = "Notification message";
        [SerializeField, Min(0f)] private float duration = 3f;

        [Header("Parts")]
        [SerializeField] private TMP_Text txtMessage;

        private float timeLeft = -1f;

        public string Message
        {
            get => message;
            set
            {
                message = value;
                UIWidgetUtil.SetText(txtMessage, message);
            }
        }

        public override void PreConstruct()
        {
            UIWidgetUtil.SetText(txtMessage, message);
        }

        /// <summary>Sets the text and restarts the timer.</summary>
        public void Show(string text, float seconds)
        {
            Message = text;
            duration = seconds;
            timeLeft = duration;
        }

        protected override void Construct()
        {
            UIWidgetUtil.SetText(txtMessage, message);
            if (timeLeft < 0f) timeLeft = duration;
        }

        private void Update()
        {
            if (timeLeft < 0f) return;
            timeLeft -= Time.unscaledDeltaTime;
            if (timeLeft <= 0f) RemoveFromParent();
        }
    }
}
