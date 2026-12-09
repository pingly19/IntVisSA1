using System;
using UnityEngine;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>Visibility states of a UI object.</summary>
    public enum UIVisibility
    {
        Visible,
        Collapsed,
        Hidden,
        HitTestInvisible,
        SelfHitTestInvisible,
    }

    public enum UIHAlign
    {
        Fill,
        Left,
        Center,
        Right,
    }

    public enum UIVAlign
    {
        Fill,
        Top,
        Center,
        Bottom,
    }

    public enum UISizeRule
    {
        Auto,
        Fill,
    }

    public enum UIBoxOrientation
    {
        Horizontal,
        Vertical,
    }

    /// <summary>Left / Top / Right / Bottom spacing in canvas pixels (top-down).</summary>
    [Serializable]
    public struct UIMargin : IEquatable<UIMargin>
    {
        public float left;
        public float top;
        public float right;
        public float bottom;

        public UIMargin(float all) : this(all, all, all, all) { }

        public UIMargin(float horizontal, float vertical) : this(horizontal, vertical, horizontal, vertical) { }

        public UIMargin(float left, float top, float right, float bottom)
        {
            this.left = left;
            this.top = top;
            this.right = right;
            this.bottom = bottom;
        }

        public static readonly UIMargin Zero = new UIMargin(0f);

        public float Horizontal => left + right;
        public float Vertical => top + bottom;

        /// <summary>Margin before the content along an axis (0 = x: left, 1 = y: top).</summary>
        public float Pre(int axis) => axis == 0 ? left : top;

        /// <summary>Margin after the content along an axis (0 = x: right, 1 = y: bottom).</summary>
        public float Post(int axis) => axis == 0 ? right : bottom;

        public float Along(int axis) => axis == 0 ? left + right : top + bottom;

        public static UIMargin operator +(UIMargin a, UIMargin b) =>
            new UIMargin(a.left + b.left, a.top + b.top, a.right + b.right, a.bottom + b.bottom);

        public static UIMargin operator -(UIMargin a, UIMargin b) =>
            new UIMargin(a.left - b.left, a.top - b.top, a.right - b.right, a.bottom - b.bottom);

        public bool Equals(UIMargin o) => left == o.left && top == o.top && right == o.right && bottom == o.bottom;
        public override bool Equals(object obj) => obj is UIMargin m && Equals(m);
        public override int GetHashCode() => (left, top, right, bottom).GetHashCode();
        public override string ToString() => $"({left}, {top}, {right}, {bottom})";
    }

    internal static class UIMath
    {
        /// <summary>
        /// Places a child of the given desired size inside an allotted span.
        /// Returns the offset from the span start and the child size.
        /// </summary>
        public static void Align(float allotted, float desired, float pre, float post, int align, out float offset, out float size)
        {
            float total = pre + post;
            if (align == 0)
            {
                offset = pre;
                size = Mathf.Max(0f, allotted - total);
                return;
            }

            size = Mathf.Max(Mathf.Min(desired, allotted - total), 0f);
            switch (align)
            {
                case 1:
                    offset = pre;
                    break;
                case 2:
                    offset = (allotted - size) * 0.5f + pre * 0.5f - post * 0.5f;
                    break;
                default:
                    offset = allotted - size - post;
                    break;
            }
        }

        /// <summary>0 fill, 1 start, 2 center, 3 end.</summary>
        public static int Code(UIHAlign a) => a == UIHAlign.Fill ? 0 : a == UIHAlign.Left ? 1 : a == UIHAlign.Center ? 2 : 3;

        public static int Code(UIVAlign a) => a == UIVAlign.Fill ? 0 : a == UIVAlign.Top ? 1 : a == UIVAlign.Center ? 2 : 3;
    }
}
