using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>
    /// Yes / no popup. Open it with <see cref="UINavigation.ShowUIConfirm(Component, string, string)"/>
    /// and listen to <see cref="onResult"/> (true = Confirm, false = Cancel or Back). The result is sent once.
    /// </summary>
    public class ConfirmDialog : UIPage
    {
        [System.Serializable]
        public class ResultEvent : UnityEvent<bool> { }

        [Header("Parts")]
        [SerializeField] private TMP_Text txtTitle;
        [SerializeField] private TMP_Text txtMessage;
        [SerializeField] private PopupBtnConfirm popupBtnConfirm;
        [SerializeField] private PopupBtnCancel popupBtnCancel;

        public ResultEvent onResult = new ResultEvent();

        private bool resultSent;

        public void Setup(string title, string message)
        {
            UIWidgetUtil.SetText(txtTitle, title);
            UIWidgetUtil.SetText(txtMessage, message);
        }

        protected override void Awake()
        {
            base.Awake();
            if (popupBtnConfirm != null) popupBtnConfirm.onClicked.AddListener(() => Close(true));
            if (popupBtnCancel != null) popupBtnCancel.onClicked.AddListener(() => Close(false));
        }

        private void Close(bool confirmed)
        {
            if (!resultSent)
            {
                resultSent = true;
                onResult.Invoke(confirmed);
            }
            UINavigation.UIGoBack(this);
        }

        public override bool HandleBack()
        {
            if (!resultSent)
            {
                resultSent = true;
                onResult.Invoke(false);
            }
            return false;
        }

        public override void FocusDefault()
        {
            if (popupBtnConfirm != null) popupBtnConfirm.FocusButton();
            else base.FocusDefault();
        }
    }
}
