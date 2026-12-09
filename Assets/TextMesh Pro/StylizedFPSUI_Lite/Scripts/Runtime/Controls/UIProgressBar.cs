using UnityEngine;
using UnityEngine.UI;

namespace Indigolay.StylizedFPSUI.Lite
{
    public enum UIProgressFill
    {
        LeftToRight,
        RightToLeft,
        FillFromCenter,
        TopToBottom,
        BottomToTop,
    }

    /// <summary>
    /// Progress bar that clips a full-size fill image, so 9-sliced fills keep their caps.
    /// Hierarchy: this object (background Image) / Fill (RectMask2D) / Fill Image.
    /// </summary>
    [ExecuteAlways]
    [AddComponentMenu("Stylized FPS UI Lite/Controls/UI Progress Bar")]
    public class UIProgressBar : MonoBehaviour
    {
        [SerializeField, Range(0f, 1f)] private float percent = 0.5f;
        [SerializeField] private UIProgressFill fillType = UIProgressFill.LeftToRight;
        [SerializeField] private RectMask2D fillMask;
        [SerializeField] private Graphic fillImage;

        public float Percent
        {
            get => percent;
            set
            {
                float v = Mathf.Clamp01(value);
                if (Mathf.Approximately(v, percent)) return;
                percent = v;
                Apply();
            }
        }

        public UIProgressFill FillType
        {
            get => fillType;
            set
            {
                fillType = value;
                Apply();
            }
        }

        public Graphic FillImage => fillImage;

        /// <summary>Fill tint (color and opacity).</summary>
        public Color FillColor
        {
            get => fillImage != null ? fillImage.color : Color.white;
            set
            {
                if (fillImage != null) fillImage.color = value;
            }
        }

        // The sides that are not cut reach past the bar: RectMask2D fades the outermost pixel inside its rect (soft
        // clipping), which hid the fill's edge and showed the background's edge as a dark line around the fill.
        private const float Overhang = 8f;

        public void Apply()
        {
            if (fillMask == null) return;
            var r = fillMask.rectTransform.rect;
            float hide = 1f - percent;
            float Cut(float size) => hide > 0f ? size * hide : -Overhang;
            // RectMask2D.padding = (left, bottom, right, top)
            Vector4 pad = new Vector4(-Overhang, -Overhang, -Overhang, -Overhang);
            switch (fillType)
            {
                case UIProgressFill.LeftToRight:
                    pad.z = Cut(r.width);
                    break;
                case UIProgressFill.RightToLeft:
                    pad.x = Cut(r.width);
                    break;
                case UIProgressFill.FillFromCenter:
                    pad.x = pad.z = hide > 0f ? r.width * hide * 0.5f : -Overhang;
                    break;
                case UIProgressFill.TopToBottom:
                    pad.y = Cut(r.height);
                    break;
                case UIProgressFill.BottomToTop:
                    pad.w = Cut(r.height);
                    break;
            }
            fillMask.padding = pad;
            if (fillImage != null) fillImage.enabled = percent > 0f;
        }

        private void OnEnable() => Apply();
        private void OnRectTransformDimensionsChange() => Apply();

#if UNITY_EDITOR
        private void OnValidate() => Apply();
#endif
    }
}
