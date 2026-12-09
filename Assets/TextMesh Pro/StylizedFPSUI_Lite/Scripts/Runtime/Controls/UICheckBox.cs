using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Indigolay.StylizedFPSUI.Lite
{
    public enum UICheckState
    {
        Unchecked,
        Checked,
        Undetermined,
    }

    /// <summary>
    /// Three-state check box with a brush per state. The HUD uses it as armor segments
    /// (Checked = full, Undetermined = partial, Unchecked = empty) with Interactable off.
    /// </summary>
    [AddComponentMenu("Stylized FPS UI Lite/Controls/UI Check Box")]
    public class UICheckBox : Selectable, IPointerClickHandler, ISubmitHandler
    {
        [Serializable]
        public class StateBrushes
        {
            public UIBrush normal = UIBrush.Create(null, Color.white);
            public UIBrush hovered = UIBrush.Create(null, Color.white);
            public UIBrush pressed = UIBrush.Create(null, Color.white);
        }

        [Serializable]
        public class CheckEvent : UnityEvent<UICheckState> { }

        [SerializeField] private UICheckState checkState;
        [SerializeField] private StateBrushes uncheckedBrushes = new StateBrushes();
        [SerializeField] private StateBrushes checkedBrushes = new StateBrushes();
        [SerializeField] private StateBrushes undeterminedBrushes = new StateBrushes();

        public CheckEvent onCheckStateChanged = new CheckEvent();

        public UICheckState CheckState
        {
            get => checkState;
            set
            {
                if (checkState == value) return;
                checkState = value;
                Refresh();
                onCheckStateChanged.Invoke(checkState);
            }
        }

        public bool IsChecked
        {
            get => checkState == UICheckState.Checked;
            set => CheckState = value ? UICheckState.Checked : UICheckState.Unchecked;
        }

        public void SetWithoutNotify(UICheckState state)
        {
            checkState = state;
            Refresh();
        }

        public void Refresh() => DoStateTransition(currentSelectionState, true);


        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            if (!(targetGraphic is Image img)) return;
            var set = checkState == UICheckState.Checked ? checkedBrushes : checkState == UICheckState.Undetermined ? undeterminedBrushes : uncheckedBrushes;
            switch (state)
            {
                case SelectionState.Highlighted:
                    set.hovered.ApplyTo(img);
                    break;
                case SelectionState.Selected:
                    (UIButton.FocusHighlightWithMouse ? set.hovered : set.normal).ApplyTo(img);
                    break;
                case SelectionState.Pressed:
                    set.pressed.ApplyTo(img);
                    break;
                default:
                    set.normal.ApplyTo(img);
                    break;
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            Toggle();
        }

        public void OnSubmit(BaseEventData eventData) => Toggle();

        private void Toggle()
        {
            if (!IsActive() || !IsInteractable()) return;
            CheckState = checkState == UICheckState.Checked ? UICheckState.Unchecked : UICheckState.Checked;
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            transition = Transition.None;
            if (isActiveAndEnabled) Refresh();
        }
#endif
    }
}
