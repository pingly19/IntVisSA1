using System.Collections.Generic;
using System.Globalization;
using TMPro;
using UnityEngine;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>Titled group of icon tiles in a wrap box, used by the icon preview pages.</summary>
    public class IconGroup : UIUserWidget
    {
        [SerializeField] private string title;
        [SerializeField] private List<Sprite> icons = new List<Sprite>();
        [SerializeField] private Vector2 iconSize = new Vector2(64f, 64f);
        [SerializeField] private float tileWidth = 132f;

        [Header("Parts")]
        [SerializeField] private TMP_Text txtTitle;
        [SerializeField] private TMP_Text txtCount;
        [SerializeField] private UIWrapBox wrapIcons;

        [Header("Prefabs")]
        [SerializeField] private IconTile iconTilePrefab;

        public override void PreConstruct()
        {
            UIWidgetUtil.SetText(txtTitle, title);
            int count = icons != null ? icons.Count : 0;
            UIWidgetUtil.SetText(txtCount, count.ToString(CultureInfo.InvariantCulture) + " ICONS");

            // Tiles are only spawned in play mode.
            if (Application.isPlaying && gameObject.scene.IsValid()) RebuildTiles();
        }

        private void RebuildTiles()
        {
            if (wrapIcons == null) return;
            var parent = wrapIcons.transform;
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                var old = parent.GetChild(i).gameObject;
                old.SetActive(false);
                Destroy(old);
            }

            if (iconTilePrefab == null || icons == null) return;
            foreach (var icon in icons)
            {
                var tile = Instantiate(iconTilePrefab, parent, false);
                if (!tile.TryGetComponent(out UISlot slot)) slot = tile.gameObject.AddComponent<UISlot>();
                // Default wrap box slot settings.
                slot.Padding = UIMargin.Zero;
                slot.HorizontalAlignment = UIHAlign.Fill;
                slot.VerticalAlignment = UIVAlign.Fill;
                tile.Setup(icon, iconSize, tileWidth);
            }
        }
    }
}
