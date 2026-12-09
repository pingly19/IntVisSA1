using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>
    /// Button with a brush per state (Normal / Hovered / Pressed / Disabled),
    /// plus Hovered / Unhovered / Pressed / Released events. Keyboard focus shows the hover look too.
    /// </summary>
    [AddComponentMenu("Stylized FPS UI Lite/Controls/UI Button")]
    public class UIButton : Button
    {
        [SerializeField] private bool useBrushes = true;
        [SerializeField] private UIBrush normalBrush = UIBrush.Create(null, Color.white);
        [SerializeField] private UIBrush hoveredBrush = UIBrush.Create(null, Color.white);
        [SerializeField] private UIBrush pressedBrush = UIBrush.Create(null, Color.white);
        [Tooltip("Leave Draw As = None to draw the Normal brush faded (default disabled look).")]
        [SerializeField] private UIBrush disabledBrush;

        [Tooltip("Content slot whose padding shifts while pressed.")]
        [SerializeField] private UISlot contentSlot;
        [SerializeField] private UIMargin normalPadding;
        [SerializeField] private UIMargin pressedPadding;

        /// <summary>
        /// When true (default, like the original design) the selected / focused button shows its hover look with mouse too.
        /// When false the selected button keeps its normal look.
        /// </summary>
        public static bool FocusHighlightWithMouse = true;

        private static bool ShowFocus => FocusHighlightWithMouse;

        /// <summary>Opacity of the Normal brush while disabled when no Disabled brush is set.</summary>
        public const float DisabledAlpha = 0.45f;

        public UnityEvent onHovered = new UnityEvent();
        public UnityEvent onUnhovered = new UnityEvent();
        public UnityEvent onPressed = new UnityEvent();
        public UnityEvent onReleased = new UnityEvent();

        private bool pointerInside;
        private bool focusHover;
        private bool hoverSent;

        private bool PointerHover => pointerInside;

        public bool IsHovered => PointerHover || focusHover;

        /// <summary>
        /// With the mouse, the pointer leaving this button also ends the hover look it shows for focus (it comes back
        /// with the next focus change). For buttons that show hover and focus with the
        /// same animation, so the focused one and the hovered one are not lit together. Off by default.
        /// </summary>
        public bool EndFocusLookOnPointerExit { get; set; }

        public UIBrush NormalBrush
        {
            get => normalBrush;
            set
            {
                normalBrush = value;
                Refresh();
            }
        }

        public UIBrush HoveredBrush
        {
            get => hoveredBrush;
            set
            {
                hoveredBrush = value;
                Refresh();
            }
        }

        public UIBrush PressedBrush
        {
            get => pressedBrush;
            set
            {
                pressedBrush = value;
                Refresh();
            }
        }

        public UIBrush DisabledBrush
        {
            get => disabledBrush;
            set
            {
                disabledBrush = value;
                Refresh();
            }
        }

        /// <summary>Re-applies the brush for the current state.</summary>
        public void Refresh() => DoStateTransition(currentSelectionState, true);

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            if (!useBrushes)
            {
                base.DoStateTransition(state, instant);
                return;
            }

            if (targetGraphic is Image || targetGraphic is UIRoundedRect)
            {
                UIBrush b;
                switch (state)
                {
                    case SelectionState.Highlighted:
                        b = hoveredBrush;
                        break;
                    case SelectionState.Pressed:
                        b = pressedBrush;
                        break;
                    case SelectionState.Selected:
                        b = ShowFocus && (focusHover || !EndFocusLookOnPointerExit) ? hoveredBrush : normalBrush;
                        break;
                    case SelectionState.Disabled:
                        if (disabledBrush.drawAs != UIDrawAs.None || disabledBrush.sprite != null)
                        {
                            b = disabledBrush;
                        }
                        else
                        {
                            b = normalBrush;
                            b.tint.a *= DisabledAlpha;
                        }
                        break;
                    default:
                        b = normalBrush;
                        break;
                }
                if (targetGraphic is Image img) b.ApplyTo(img);
                else b.ApplyTo((UIRoundedRect)targetGraphic);
            }

            if (contentSlot != null)
                contentSlot.Padding = state == SelectionState.Pressed ? pressedPadding : normalPadding;
        }

        // Sends onHovered / onUnhovered when the hover state (pointer or focus) changes.
        private void UpdateHover()
        {
            bool hovered = IsHovered;
            if (hovered == hoverSent || !IsInteractable()) return;
            hoverSent = hovered;
            if (hovered) onHovered.Invoke();
            else onUnhovered.Invoke();
        }

        public override void OnPointerEnter(PointerEventData eventData)
        {
            base.OnPointerEnter(eventData);
            pointerInside = true;
            UpdateHover();
        }

        public override void OnPointerExit(PointerEventData eventData)
        {
            base.OnPointerExit(eventData);
            pointerInside = false;
            if (EndFocusLookOnPointerExit) focusHover = false;
            UpdateHover();
            if (EndFocusLookOnPointerExit) Refresh();
        }

        public override void OnPointerDown(PointerEventData eventData)
        {
            base.OnPointerDown(eventData);
            if (eventData.button == PointerEventData.InputButton.Left && IsInteractable()) onPressed.Invoke();
        }

        public override void OnPointerUp(PointerEventData eventData)
        {
            base.OnPointerUp(eventData);
            if (eventData.button == PointerEventData.InputButton.Left && IsInteractable()) onReleased.Invoke();
        }

        public override void OnSelect(BaseEventData eventData)
        {
            base.OnSelect(eventData);
            if (ShowFocus) focusHover = true;
            UpdateHover();
            if (EndFocusLookOnPointerExit) Refresh();
        }

        public override void OnDeselect(BaseEventData eventData)
        {
            base.OnDeselect(eventData);
            focusHover = false;
            UpdateHover();
        }

        public override void OnSubmit(BaseEventData eventData)
        {
            if (IsActive() && IsInteractable()) onPressed.Invoke();
            base.OnSubmit(eventData);
        }

        protected override void OnDisable()
        {
            pointerInside = false;
            focusHover = false;
            // A page hidden while this button is hovered or focused (tab switch, page closed): end the hover so the
            // hover look does not come back with the page.
            if (hoverSent)
            {
                hoverSent = false;
                onUnhovered.Invoke();
            }
            base.OnDisable();
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            if (useBrushes && transition != Transition.None) transition = Transition.None;
            if (isActiveAndEnabled) Refresh();
        }
#endif
    }
}
