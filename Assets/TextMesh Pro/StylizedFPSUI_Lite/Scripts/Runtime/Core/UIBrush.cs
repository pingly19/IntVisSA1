using System;
using UnityEngine;
using UnityEngine.UI;

namespace Indigolay.StylizedFPSUI.Lite
{
    public enum UIDrawAs
    {
        /// <summary>Draws nothing (the image still receives clicks).</summary>
        None,
        /// <summary>Stretches the whole sprite.</summary>
        Image,
        /// <summary>9-slice using the sprite's borders.</summary>
        Box,
        /// <summary>9-slice without the center.</summary>
        Border,
        /// <summary>Rounded box in the tint color with an optional outline (drawn by a <see cref="UIRoundedRect"/>).</summary>
        RoundedBox,
    }

    /// <summary>
    /// A sprite + tint + draw mode, applied to an <see cref="Image"/>. Used for button / check box
    /// states.
    /// </summary>
    [Serializable]
    public struct UIBrush
    {
        public UIDrawAs drawAs;
        public Sprite sprite;
        public Color tint;
        [Tooltip("Scales 9-slice borders (Image.pixelsPerUnitMultiplier).")]
        public float borderScale;
        public Material material;
        [Tooltip("RoundedBox: corner radii (top-left, top-right, bottom-right, bottom-left).")]
        public Vector4 cornerRadii;
        [Tooltip("RoundedBox: outline color.")]
        public Color outlineColor;
        [Tooltip("RoundedBox: outline width (0 = none).")]
        public float outlineWidth;

        public static UIBrush Create(Sprite sprite, Color tint, UIDrawAs drawAs = UIDrawAs.Image, float borderScale = 1f)
        {
            return new UIBrush { sprite = sprite, tint = tint, drawAs = drawAs, borderScale = borderScale };
        }

        public bool IsSet => drawAs != UIDrawAs.None || sprite != null || tint.a > 0f;

        public void ApplyTo(Image img)
        {
            if (img == null) return;
            if (drawAs == UIDrawAs.None)
            {
                img.color = new Color(1f, 1f, 1f, 0f);
                return;
            }

            if (img.sprite != sprite) img.sprite = sprite;
            if (img.material != material && (material != null || img.material != img.defaultMaterial)) img.material = material;
            bool sliced = (drawAs == UIDrawAs.Box || drawAs == UIDrawAs.Border) && sprite != null && sprite.border != Vector4.zero;
            img.type = sliced ? Image.Type.Sliced : Image.Type.Simple;
            img.fillCenter = drawAs != UIDrawAs.Border;
            img.pixelsPerUnitMultiplier = borderScale > 0f ? borderScale : 1f;
            img.color = tint;
        }

        /// <summary>Applies a RoundedBox brush (fill, outline, radii); None hides it.</summary>
        public void ApplyTo(UIRoundedRect rect)
        {
            if (rect == null) return;
            if (drawAs == UIDrawAs.None)
            {
                rect.color = new Color(1f, 1f, 1f, 0f);
                rect.OutlineColor = new Color(0f, 0f, 0f, 0f);
                return;
            }
            rect.color = tint;
            rect.CornerRadii = cornerRadii;
            rect.OutlineColor = outlineColor;
            rect.OutlineWidth = outlineWidth;
        }
    }
}
