using UnityEngine;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>
    /// Horizontal or vertical box.
    /// Each child's <see cref="UISlot"/> sets its padding, alignment and Auto / Fill size rule.
    /// </summary>
    [AddComponentMenu("Stylized FPS UI Lite/Layout/UI Box")]
    public class UIBox : UIPanel
    {
        [SerializeField] private UIBoxOrientation orientation = UIBoxOrientation.Horizontal;

        public UIBoxOrientation Orientation
        {
            get => orientation;
            set
            {
                if (orientation == value) return;
                orientation = value;
                SetDirty();
            }
        }

        private bool IsMain(int axis) => (axis == 0) == (orientation == UIBoxOrientation.Horizontal);

        protected override float ComputeDesired(int axis)
        {
            bool main = IsMain(axis);
            float sum = 0f, max = 0f;
            for (int i = 0; i < children.Count; i++)
            {
                float d = Desired(children[i], axis) + PaddingOf(i).Along(axis);
                if (main) sum += d;
                else max = Mathf.Max(max, d);
            }
            return main ? sum : max;
        }

        protected override void Arrange(int axis)
        {
            float allotted = RectTransform.rect.size[axis];
            if (!IsMain(axis))
            {
                for (int i = 0; i < children.Count; i++)
                {
                    var p = PaddingOf(i);
                    UIMath.Align(allotted, Desired(children[i], axis), p.Pre(axis), p.Post(axis), AlignOf(i, axis), out float off, out float size);
                    Place(children[i], axis, off, size);
                }
                return;
            }

            float stretchTotal = 0f, fixedTotal = 0f;
            for (int i = 0; i < children.Count; i++)
            {
                var s = slots[i];
                if (s != null && s.SizeRule == UISizeRule.Fill) stretchTotal += s.FillWeight;
                else fixedTotal += Desired(children[i], axis);
                fixedTotal += PaddingOf(i).Along(axis);
            }

            float nonFixed = Mathf.Max(0f, allotted - fixedTotal);
            float pos = 0f;
            for (int i = 0; i < children.Count; i++)
            {
                var s = slots[i];
                float desired = Desired(children[i], axis);
                float childSize = s != null && s.SizeRule == UISizeRule.Fill
                    ? (stretchTotal > 0f ? nonFixed * s.FillWeight / stretchTotal : 0f)
                    : desired;
                var p = PaddingOf(i);
                float slotSize = childSize + p.Along(axis);
                UIMath.Align(slotSize, desired, p.Pre(axis), p.Post(axis), AlignOf(i, axis), out float off, out float size);
                Place(children[i], axis, pos + off, size);
                pos += slotSize;
            }
        }
    }
}
