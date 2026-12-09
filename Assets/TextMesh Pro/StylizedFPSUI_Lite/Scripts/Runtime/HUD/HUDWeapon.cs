using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>
    /// Weapon slots with ammo counter. Slot 0 is the main weapon (big panel with ammo);
    /// slots 1-3 are the small panels above it.
    /// </summary>
    public class HUDWeapon : UIUserWidget
    {
        // Ammo colors (linear) as sRGB: low (1, 0.18, 0.15) and normal (0.775822 grey).
        private static readonly Color LowColor = new Color(1f, 0.4614f, 0.4236f, 1f);
        private static readonly Color NormalColor = new Color(0.8941f, 0.8941f, 0.8941f, 1f);
        private const int SlotCount = 4;

        [Tooltip("Icon per slot. Empty entries take the icon currently shown in that slot.")]
        [SerializeField] private List<Sprite> slotIcons = new List<Sprite>();
        [SerializeField] private List<string> slotKeys = new List<string> { "1", "2", "3", "4" };
        [SerializeField] private List<int> slotMag = new List<int> { 30, 0, 6, 2 };
        [SerializeField] private List<int> slotMagSize = new List<int> { 30, 0, 6, 2 };
        [SerializeField] private List<int> slotReserve = new List<int> { 52, 0, 36, 0 };

        [Header("Parts")]
        [SerializeField] private Image imgSlotIcon1;
        [SerializeField] private Image imgSlotIcon2;
        [SerializeField] private Image imgSlotIcon3;
        [SerializeField] private Image imgSlotIcon4;
        [SerializeField] private TMP_Text txtSlotKey1;
        [SerializeField] private TMP_Text txtSlotKey2;
        [SerializeField] private TMP_Text txtSlotKey3;
        [SerializeField] private TMP_Text txtSlotKey4;
        [SerializeField] private TMP_Text txtAmmoMag;
        [SerializeField] private TMP_Text txtAmmoReserve;
        [SerializeField] private GameObject hboxAmmo;

        private int lastMag;
        private float ammoPop;

        public override void PreConstruct()
        {
            ApplySlots();
        }

        /// <summary>Sets the main weapon's ammo. The magazine number pops when it goes down and turns red at 25% or less.</summary>
        public void SetAmmo(int mag, int magSize, int reserve)
        {
            Set(slotMag, 0, mag);
            Set(slotMagSize, 0, magSize);
            Set(slotReserve, 0, reserve);
            if (mag < lastMag) ammoPop = 1f;
            lastMag = mag;
            UIWidgetUtil.SetText(txtAmmoMag, UIWidgetUtil.Group(mag));
            UIWidgetUtil.SetText(txtAmmoReserve, UIWidgetUtil.Group(reserve));
            if (txtAmmoMag != null) txtAmmoMag.color = mag * 4 <= magSize ? LowColor : NormalColor;
        }

        /// <summary>Refreshes icons, keys and ammo from the slot lists.</summary>
        public void ApplySlots()
        {
            FillMissingIcons();
            for (int i = 0; i < SlotCount; i++)
            {
                var icon = IconImage(i);
                var sprite = Get(slotIcons, i);
                if (icon != null && sprite != null) icon.sprite = sprite;
                UIWidgetUtil.SetText(KeyText(i), Get(slotKeys, i, string.Empty));
            }
            SetAmmo(Get(slotMag, 0), Get(slotMagSize, 0), Get(slotReserve, 0));
            SetVis(hboxAmmo, Get(slotMagSize, 0) > 0 ? UIVisibility.SelfHitTestInvisible : UIVisibility.Collapsed);
        }

        /// <summary>Removes ammo from the main weapon. Returns false (nothing removed) when the magazine has less than amount.</summary>
        public bool ConsumeAmmo(int amount)
        {
            int mag = Get(slotMag, 0);
            if (mag < amount) return false;
            SetAmmo(mag - amount, Get(slotMagSize, 0), Get(slotReserve, 0));
            return true;
        }

        /// <summary>Refills the main weapon's magazine from its reserve. Returns false when nothing could be loaded.</summary>
        public bool Reload()
        {
            int mag = Get(slotMag, 0), magSize = Get(slotMagSize, 0), reserve = Get(slotReserve, 0);
            int load = Mathf.Min(magSize - mag, reserve);
            if (load <= 0) return false;
            SetAmmo(mag + load, magSize, reserve - load);
            ammoPop = 1f;
            return true;
        }

        /// <summary>Per-frame magazine pop (called by Update).</summary>
        public void UpdateEffects(float deltaTime)
        {
            if (ammoPop <= 0f) return;
            ammoPop = Mathf.Max(ammoPop - deltaTime * 5f, 0f);
            if (txtAmmoMag != null)
            {
                float s = ammoPop * 0.3f + 1f;
                txtAmmoMag.rectTransform.localScale = new Vector3(s, s, 1f);
            }
        }

        private void Update()
        {
            UpdateEffects(Time.unscaledDeltaTime);
        }

        private Image IconImage(int i) => i switch
        {
            0 => imgSlotIcon1,
            1 => imgSlotIcon2,
            2 => imgSlotIcon3,
            _ => imgSlotIcon4,
        };

        private TMP_Text KeyText(int i) => i switch
        {
            0 => txtSlotKey1,
            1 => txtSlotKey2,
            2 => txtSlotKey3,
            _ => txtSlotKey4,
        };

        // Unassigned icons default to the sprites the slots show in the prefab (same order as the slots).
        private void FillMissingIcons()
        {
            if (slotIcons == null) slotIcons = new List<Sprite>();
            while (slotIcons.Count < SlotCount) slotIcons.Add(null);
            for (int i = 0; i < SlotCount; i++)
            {
                var img = IconImage(i);
                if (slotIcons[i] == null && img != null) slotIcons[i] = img.sprite;
            }
        }

        private static T Get<T>(List<T> list, int i, T fallback = default) =>
            list != null && i >= 0 && i < list.Count ? list[i] : fallback;

        private static void Set<T>(List<T> list, int i, T value)
        {
            if (list != null && i >= 0 && i < list.Count) list[i] = value;
        }

        // Sets the visibility without adding components where plain activation is equivalent (edit-mode safe).
        private static void SetVis(GameObject go, UIVisibility v)
        {
            if (go == null) return;
            if (go.TryGetComponent(out UIWidget w))
            {
                w.Visibility = v;
                return;
            }
            bool needsWidget = v == UIVisibility.Hidden || v == UIVisibility.HitTestInvisible ||
                               (v == UIVisibility.SelfHitTestInvisible && go.TryGetComponent(out Graphic _));
            if (needsWidget && Application.isPlaying)
            {
                UIWidget.SetVisibility(go, v);
                return;
            }
            bool on = v != UIVisibility.Collapsed;
            if (go.activeSelf != on) go.SetActive(on);
        }
    }
}
