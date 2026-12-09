using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>
    /// Base class of the kit's layout panels. They use box layout rules (desired size bottom-up,
    /// per-child padding and alignment via <see cref="UISlot"/>) so screens keep their designed
    /// proportions. Works in edit mode like any Unity layout group.
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    public abstract class UIPanel : UIBehaviour, ILayoutElement, ILayoutGroup
    {
        protected readonly List<RectTransform> children = new List<RectTransform>();
        protected readonly List<UISlot> slots = new List<UISlot>();
        protected DrivenRectTransformTracker tracker;
        private Vector2 desired;
        private RectTransform rect;

        protected RectTransform RectTransform => rect != null ? rect : (rect = (RectTransform)transform);

        /// <summary>Slot values used for children without a <see cref="UISlot"/>.</summary>
        protected virtual UIHAlign DefaultHAlign => UIHAlign.Fill;
        protected virtual UIVAlign DefaultVAlign => UIVAlign.Fill;

        // ───────── ILayoutElement ─────────
        public virtual void CalculateLayoutInputHorizontal()
        {
            Gather();
            desired.x = ComputeDesired(0);
        }

        public virtual void CalculateLayoutInputVertical()
        {
            desired.y = ComputeDesired(1);
        }

        public virtual float minWidth => 0f;
        public virtual float preferredWidth => desired.x;
        public virtual float flexibleWidth => 0f;
        public virtual float minHeight => 0f;
        public virtual float preferredHeight => desired.y;
        public virtual float flexibleHeight => 0f;

        /// <summary>Higher than Image (0) so a panel with a background Image reports the content size.</summary>
        public virtual int layoutPriority => 1;

        // ───────── ILayoutGroup ─────────
        public void SetLayoutHorizontal()
        {
            tracker.Clear();
            Arrange(0);
        }

        public void SetLayoutVertical()
        {
            Arrange(1);
        }

        protected abstract float ComputeDesired(int axis);
        protected abstract void Arrange(int axis);

        // ───────── Helpers ─────────
        protected virtual bool IncludeChild(RectTransform child, int index) => true;

        protected void Gather()
        {
            children.Clear();
            slots.Clear();
            var t = RectTransform;
            for (int i = 0; i < t.childCount; i++)
            {
                var c = t.GetChild(i) as RectTransform;
                if (c == null || !c.gameObject.activeInHierarchy) continue;
                if (c.TryGetComponent(out ILayoutIgnorer ig) && ig.ignoreLayout) continue;
                if (!IncludeChild(c, i)) continue;
                children.Add(c);
                c.TryGetComponent(out UISlot s);
                slots.Add(s);
            }
        }

        protected UIMargin PaddingOf(int i) => slots[i] != null ? slots[i].Padding : UIMargin.Zero;

        protected int AlignOf(int i, int axis)
        {
            if (slots[i] != null) return slots[i].AlignCode(axis);
            return axis == 0 ? UIMath.Code(DefaultHAlign) : UIMath.Code(DefaultVAlign);
        }

        protected static float Desired(RectTransform c, int axis) => LayoutUtility.GetPreferredSize(c, axis);

        /// <summary>Places a child along one axis, measured from the panel's left / top edge.</summary>
        protected void Place(RectTransform c, int axis, float pos, float size)
        {
            tracker.Add(this, c, DrivenTransformProperties.Anchors |
                (axis == 0
                    ? DrivenTransformProperties.AnchoredPositionX | DrivenTransformProperties.SizeDeltaX
                    : DrivenTransformProperties.AnchoredPositionY | DrivenTransformProperties.SizeDeltaY));
            c.SetInsetAndSizeFromParentEdge(axis == 0 ? RectTransform.Edge.Left : RectTransform.Edge.Top, pos, size);
        }

        // ───────── Dirty handling (same pattern as Unity's LayoutGroup) ─────────
        protected override void OnEnable()
        {
            base.OnEnable();
            SetDirty();
        }

        protected override void OnDisable()
        {
            tracker.Clear();
            LayoutRebuilder.MarkLayoutForRebuild(RectTransform);
            base.OnDisable();
        }

        protected override void OnRectTransformDimensionsChange()
        {
            base.OnRectTransformDimensionsChange();
            if (IsActive()) SetDirty();
        }

        protected virtual void OnTransformChildrenChanged()
        {
            SetDirty();
        }

        protected override void OnDidApplyAnimationProperties()
        {
            SetDirty();
        }

        public void SetDirty()
        {
            if (!IsActive()) return;
            if (!CanvasUpdateRegistry.IsRebuildingLayout())
                LayoutRebuilder.MarkLayoutForRebuild(RectTransform);
            else
                StartCoroutine(DelayedSetDirty());
        }

        private IEnumerator DelayedSetDirty()
        {
            yield return null;
            LayoutRebuilder.MarkLayoutForRebuild(RectTransform);
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            SetDirty();
        }
#endif
    }
}
