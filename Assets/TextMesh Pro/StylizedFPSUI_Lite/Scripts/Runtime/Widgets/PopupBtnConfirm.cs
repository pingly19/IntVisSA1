using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>Confirm button of popups.</summary>
    public class PopupBtnConfirm : UIUserWidget
    {
        [SerializeField] private string btnText = "Confirm";
        [SerializeField] private Sprite btnIcon;
        [SerializeField] private bool showIcon;

        [Header("Parts")]
        [SerializeField] private UIButton buttonMain;
        [SerializeField] private TMP_Text btnName;
        [SerializeField] private Image imgIcon;

        public UnityEvent onClicked = new UnityEvent();

        public UIButton Button => buttonMain;

        public string Text
        {
            get => btnText;
            set
            {
                btnText = value;
                PreConstruct();
            }
        }

        public override void PreConstruct()
        {
            UIWidgetUtil.SetText(btnName, btnText);
            UIWidgetUtil.SetIcon(imgIcon, btnIcon, showIcon);
        }

        protected override void Awake()
        {
            base.Awake();
            if (buttonMain == null) return;
            buttonMain.EndFocusLookOnPointerExit = true;   // hover and focus share one animation
            buttonMain.onHovered.AddListener(() => PlayAnimation("Anim_Hover"));
            buttonMain.onUnhovered.AddListener(() => PlayAnimation("Anim_Unhover"));
            buttonMain.onPressed.AddListener(() => PlayAnimation("Anim_Press"));
            buttonMain.onClick.AddListener(() =>
            {
                PlayAnimation("Anim_Press");
                onClicked.Invoke();
            });
        }

        public void FocusButton() => SetFocus(buttonMain);
    }
}
