using UnityEngine;
using UnityEngine.UI;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>
    /// Per-child layout settings read by <see cref="UIBox"/>, <see cref="UIOverlay"/>, <see cref="UISwitcher"/>
    /// and <see cref="UIWrapBox"/>.
    /// Padding is in canvas pixels, top-down (Left, Top, Right, Bottom).
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [AddComponentMenu("Stylized FPS UI Lite/Layout/UI Slot")]
    public class UISlot : MonoBehaviour
    {
        [SerializeField] private UIMargin padding;
        [SerializeField] private UIHAlign horizontalAlignment = UIHAlign.Fill;
        [SerializeField] private UIVAlign verticalAlignment = UIVAlign.Fill;
        [Tooltip("Box panels only: Auto uses the child's preferred size, Fill shares the remaining space by Fill Weight.")]
        [SerializeField] private UISizeRule sizeRule = UISizeRule.Auto;
        [SerializeField, Min(0f)] private float fillWeight = 1f;

        public UIMargin Padding
        {
            get => padding;
            set
            {
                if (padding.Equals(value)) return;
                padding = value;
                MarkDirty();
            }
        }

        public UIHAlign HorizontalAlignment
        {
            get => horizontalAlignment;
            set
            {
                if (horizontalAlignment == value) return;
                horizontalAlignment = value;
                MarkDirty();
            }
        }

        public UIVAlign VerticalAlignment
        {
            get => verticalAlignment;
            set
            {
                if (verticalAlignment == value) return;
                verticalAlignment = value;
                MarkDirty();
            }
        }

        public UISizeRule SizeRule
        {
            get => sizeRule;
            set
            {
                if (sizeRule == value) return;
                sizeRule = value;
                MarkDirty();
            }
        }

        public float FillWeight
        {
            get => fillWeight;
            set
            {
                if (Mathf.Approximately(fillWeight, value)) return;
                fillWeight = value;
                MarkDirty();
            }
        }

        public int AlignCode(int axis) => axis == 0 ? UIMath.Code(horizontalAlignment) : UIMath.Code(verticalAlignment);

        public void MarkDirty()
        {
            if (transform.parent is RectTransform parent)
                LayoutRebuilder.MarkLayoutForRebuild(parent);
        }

        private void OnEnable() => MarkDirty();
        private void OnDisable() => MarkDirty();

#if UNITY_EDITOR
        private void OnValidate()
        {
            fillWeight = Mathf.Max(0f, fillWeight);
            MarkDirty();
        }
#endif
    }
}
