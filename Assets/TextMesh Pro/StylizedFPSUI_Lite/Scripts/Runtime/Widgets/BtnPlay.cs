using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>Large "Play" button with a light sweep on hover / focus.</summary>
    public class BtnPlay : UIUserWidget
    {
        [SerializeField] private string btnText = "Text";
        [SerializeField] private Sprite btnIcon;
        [SerializeField] private bool showIcon;

        [Header("Parts")]
        [SerializeField] private UIButton buttonMain;
        [SerializeField] private FXShine fxShine;
        [SerializeField] private Image imgIcon;
        [SerializeField] private TMP_Text btnName;

        public UnityEvent onClicked = new UnityEvent();

        public UIButton Button => buttonMain;

        public override void PreConstruct()
        {
            UIWidgetUtil.SetText(btnName, btnText);
            UIWidgetUtil.SetIcon(imgIcon, btnIcon, showIcon);
        }

        protected override void Awake()
        {
            base.Awake();
            if (buttonMain == null) return;
            // Keyboard focus also raises onHovered, so focus plays the shine and Anim_Hover too.
            buttonMain.EndFocusLookOnPointerExit = true;   // hover and focus share one animation
            buttonMain.onHovered.AddListener(() =>
            {
                if (fxShine != null) fxShine.Play();
                PlayAnimation("Anim_Hover");
            });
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
