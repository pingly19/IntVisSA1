using UnityEngine;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>
    /// Stacks its children on top of each other, each aligned inside the panel by its <see cref="UISlot"/>.
    /// Optional width / height overrides make it a fixed-size box, and it is also
    /// used for Border and Button content.
    /// </summary>
    [AddComponentMenu("Stylized FPS UI Lite/Layout/UI Overlay")]
    public class UIOverlay : UIPanel
    {
        [Tooltip("Desired width; -1 = from the content.")]
        [SerializeField] private float widthOverride = -1f;
        [Tooltip("Desired height; -1 = from the content.")]
        [SerializeField] private float heightOverride = -1f;
        [SerializeField] private float minDesiredWidth = -1f;
        [SerializeField] private float minDesiredHeight = -1f;
        [SerializeField] private float maxDesiredWidth = -1f;
        [SerializeField] private float maxDesiredHeight = -1f;

        [Tooltip("Alignment of children without a UI Slot.")]
        [SerializeField] private UIHAlign defaultHorizontal = UIHAlign.Left;
        [SerializeField] private UIVAlign defaultVertical = UIVAlign.Top;

        protected override UIHAlign DefaultHAlign => defaultHorizontal;
        protected override UIVAlign DefaultVAlign => defaultVertical;

        public float WidthOverride
        {
            get => widthOverride;
            set
            {
                widthOverride = value;
                SetDirty();
            }
        }

        public float HeightOverride
        {
            get => heightOverride;
            set
            {
                heightOverride = value;
                SetDirty();
            }
        }

        protected override float ComputeDesired(int axis)
        {
            float over = axis == 0 ? widthOverride : heightOverride;
            float d;
            if (over >= 0f)
            {
                d = over;
            }
            else
            {
                d = 0f;
                for (int i = 0; i < children.Count; i++)
                    d = Mathf.Max(d, Desired(children[i], axis) + PaddingOf(i).Along(axis));
            }

            float min = axis == 0 ? minDesiredWidth : minDesiredHeight;
            float max = axis == 0 ? maxDesiredWidth : maxDesiredHeight;
            if (min >= 0f) d = Mathf.Max(d, min);
            if (max >= 0f) d = Mathf.Min(d, max);
            return d;
        }

        protected override void Arrange(int axis)
        {
            float allotted = RectTransform.rect.size[axis];
            for (int i = 0; i < children.Count; i++)
            {
                var p = PaddingOf(i);
                UIMath.Align(allotted, Desired(children[i], axis), p.Pre(axis), p.Post(axis), AlignOf(i, axis), out float off, out float size);
                Place(children[i], axis, off, size);
            }
        }
    }
}
