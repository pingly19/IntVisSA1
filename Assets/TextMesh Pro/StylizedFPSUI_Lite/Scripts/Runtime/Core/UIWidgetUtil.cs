using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>Small helpers shared by the widget scripts.</summary>
    public static class UIWidgetUtil
    {
        /// <summary>Sets a label text (ignores null labels).</summary>
        public static void SetText(TMP_Text label, string text)
        {
            if (label != null && label.text != text) label.text = text ?? string.Empty;
        }

        /// <summary>Sets an image sprite and shows it (Visible) or collapses it.</summary>
        public static void SetIcon(Image image, Sprite sprite, bool show)
        {
            if (image == null) return;
            if (sprite != null) image.sprite = sprite;
            SetShown(image.gameObject, show);
        }

        /// <summary>Activates / deactivates an object without touching an existing UIWidget state.</summary>
        public static void SetShown(GameObject go, bool show)
        {
            if (go == null) return;
            if (go.TryGetComponent(out UIWidget w)) w.Visibility = show ? UIVisibility.Visible : UIVisibility.Collapsed;
            else if (go.activeSelf != show) go.SetActive(show);
        }

        /// <summary>Formats a number with thousands separators.</summary>
        public static string Group(int value) => value.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
    }
}
