using UnityEngine;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>
    /// Places children left to right and starts a new line when the next child does not fit.
    /// </summary>
    [AddComponentMenu("Stylized FPS UI Lite/Layout/UI Wrap Box")]
    public class UIWrapBox : UIPanel
    {
        [Tooltip("Space between children (X) and between lines (Y).")]
        [SerializeField] private Vector2 innerSlotPadding;
        [Tooltip("Wrap at Wrap Size instead of the panel width.")]
        [SerializeField] private bool explicitWrapSize;
        [SerializeField] private float wrapSize = 500f;
        [SerializeField] private UIHAlign lineAlignment = UIHAlign.Left;

        protected override UIHAlign DefaultHAlign => UIHAlign.Left;
        protected override UIVAlign DefaultVAlign => UIVAlign.Top;

        private float LineWidth(bool forDesired)
        {
            if (explicitWrapSize) return wrapSize;
            if (forDesired) return float.MaxValue;
            float w = RectTransform.rect.width;
            return w > 0f ? w : float.MaxValue;
        }

        // Lays out the children; calls place(i, x, y, w, h, lineHeight) and returns the used size.
        private Vector2 Flow(float lineWidth, System.Action<int, float, float, float, float, float, float> place)
        {
            float x = 0f, y = 0f, lineH = 0f, maxX = 0f;
            int lineStart = 0;
            for (int i = 0; i <= children.Count; i++)
            {
                bool end = i == children.Count;
                float w = 0f, h = 0f;
                if (!end)
                {
                    var p = PaddingOf(i);
                    w = Desired(children[i], 0) + p.Horizontal;
                    h = Desired(children[i], 1) + p.Vertical;
                }

                bool wrap = !end && i > lineStart && x + w > lineWidth;
                if (end || wrap)
                {
                    float used = x - (i > lineStart ? innerSlotPadding.x : 0f);
                    if (place != null)
                    {
                        float shift = 0f;
                        if (!explicitWrapSize || lineWidth < float.MaxValue)
                        {
                            if (lineAlignment == UIHAlign.Center) shift = (Mathf.Min(lineWidth, RectTransform.rect.width) - used) * 0.5f;
                            else if (lineAlignment == UIHAlign.Right) shift = Mathf.Min(lineWidth, RectTransform.rect.width) - used;
                        }
                        float cx = 0f;
                        for (int j = lineStart; j < i; j++)
                        {
                            var p = PaddingOf(j);
                            float cw = Desired(children[j], 0) + p.Horizontal;
                            float ch = Desired(children[j], 1) + p.Vertical;
                            place(j, shift + cx, y, cw, ch, lineH, 0f);
                            cx += cw + innerSlotPadding.x;
                        }
                    }
                    maxX = Mathf.Max(maxX, used);
                    if (end) break;
                    y += lineH + innerSlotPadding.y;
                    x = 0f;
                    lineH = 0f;
                    lineStart = i;
                }

                x += w + innerSlotPadding.x;
                lineH = Mathf.Max(lineH, h);
            }
            return new Vector2(maxX, children.Count > 0 ? y + lineH : 0f);
        }

        protected override float ComputeDesired(int axis)
        {
            if (axis == 0)
            {
                // width: everything on one line (or the explicit wrap size)
                var one = Flow(LineWidth(true), null);
                return explicitWrapSize ? Mathf.Min(one.x, wrapSize) : one.x;
            }
            // height: the width is already known here (Unity lays out horizontally first), so wrap at it
            return Flow(LineWidth(false), null).y;
        }

        protected override void Arrange(int axis)
        {
            Flow(LineWidth(false), (i, x, y, w, h, lineH, _) =>
            {
                var p = PaddingOf(i);
                if (axis == 0)
                {
                    Place(children[i], 0, x + p.left, Mathf.Max(0f, w - p.Horizontal));
                }
                else
                {
                    UIMath.Align(lineH, h - p.Vertical, p.top, p.bottom, AlignOf(i, 1), out float off, out float size);
                    Place(children[i], 1, y + off, size);
                }
            });
        }
    }
}
