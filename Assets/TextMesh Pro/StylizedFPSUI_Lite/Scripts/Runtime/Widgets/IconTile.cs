using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>
    /// Icon preview tile: icon, name derived from the texture name and a highlight on mouse hover.
    /// </summary>
    public class IconTile : UIUserWidget, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private Sprite icon;
        [SerializeField] private Vector2 iconSize = new Vector2(64f, 64f);
        [SerializeField] private float tileWidth = 132f;

        [Header("Parts")]
        [SerializeField] private UIOverlay sizeTile;
        [SerializeField] private UIOverlay sizeIcon;
        [SerializeField] private Image imgIcon;
        [SerializeField] private TMP_Text txtName;
        [SerializeField] private GameObject imgHighlight;

        /// <summary>Sets the icon, icon size and tile width, and refreshes the tile.</summary>
        public void Setup(Sprite newIcon, Vector2 newIconSize, float newTileWidth)
        {
            icon = newIcon;
            iconSize = newIconSize;
            tileWidth = newTileWidth;
            PreConstruct();
        }

        public override void PreConstruct()
        {
            if (imgIcon != null) imgIcon.sprite = icon;
            if (sizeIcon != null)
            {
                sizeIcon.WidthOverride = iconSize.x;
                sizeIcon.HeightOverride = iconSize.y;
            }
            if (sizeTile != null) sizeTile.WidthOverride = tileWidth;

            string objectName = icon != null ? icon.name : "None";
            UIWidgetUtil.SetText(txtName, ReplaceIgnoreCase(ReplaceIgnoreCase(objectName, "T_Icon_"), "Item_"));
        }

        private bool pointerInside;

        private void OnDisable()
        {
            pointerInside = false;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            pointerInside = true;
            UpdateHighlight();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            pointerInside = false;
            UpdateHighlight();
        }

        // Highlight while the pointer is over the tile.
        private void UpdateHighlight()
        {
            bool show = pointerInside;
            if (imgHighlight != null)
                UIWidget.SetVisibility(imgHighlight, show ? UIVisibility.HitTestInvisible : UIVisibility.Collapsed);
        }

        // Removes every occurrence of 'from' in 'source', ignoring case.
        private static string ReplaceIgnoreCase(string source, string from)
        {
            if (string.IsNullOrEmpty(source)) return source;
            int i = source.IndexOf(from, StringComparison.OrdinalIgnoreCase);
            while (i >= 0)
            {
                source = source.Remove(i, from.Length);
                i = source.IndexOf(from, i, StringComparison.OrdinalIgnoreCase);
            }
            return source;
        }
    }
}
