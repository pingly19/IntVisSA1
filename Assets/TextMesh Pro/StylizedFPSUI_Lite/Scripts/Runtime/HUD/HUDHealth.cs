using TMPro;
using UnityEngine;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>Player name, HP bar with a damage trail and armor pips.</summary>
    public class HUDHealth : UIUserWidget
    {
        // Text colors (linear) as sRGB: low HP (1, 0.18, 0.15) and normal (0.775822 grey).
        private static readonly Color LowColor = new Color(1f, 0.4614f, 0.4236f, 1f);
        private static readonly Color NormalColor = new Color(0.8941f, 0.8941f, 0.8941f, 1f);

        [Header("Parts")]
        [SerializeField] private TMP_Text txtHPCurrent;
        [SerializeField] private TMP_Text txtHPMax;
        [SerializeField] private UIProgressBar hp;
        [SerializeField] private UIProgressBar hpTrail;
        [SerializeField] private Transform hboxArmorPips;

        private float healthPercent = 1f;
        private float healthMax = 100f;
        private float hpDisplayPercent = 1f;
        private float trailPercent = 1f;
        private float trailHoldTime;

        /// <summary>Health ratio currently shown by the bar (rises smoothly when healing).</summary>
        public float HPDisplayPercent => hpDisplayPercent;

        /// <summary>Target health ratio (0..1) from the last SetHealth.</summary>
        public float HealthPercent => healthPercent;

        /// <summary>Sets health. Damage drops the bar at once and leaves a trail; healing fills it smoothly.</summary>
        public void SetHealth(float current, float max)
        {
            healthMax = max;
            float pct = Mathf.Clamp01(SafeDivide(current, max));
            if (pct < healthPercent)
            {
                trailHoldTime = 0.5f;
                hpDisplayPercent = pct;
            }
            healthPercent = pct;
            ApplyHealthDisplay();
            UIWidgetUtil.SetText(txtHPMax, UIWidgetUtil.Group(RoundHalfUp(max)));
        }

        /// <summary>Fills the armor pips (checked = full) by current / max.</summary>
        public void SetArmor(float current, float max)
        {
            if (hboxArmorPips == null) return;
            int count = hboxArmorPips.childCount;
            int filled = Mathf.CeilToInt(Mathf.Clamp01(SafeDivide(current, max)) * count);
            for (int i = 0; i < count; i++)
            {
                if (hboxArmorPips.GetChild(i).TryGetComponent(out UICheckBox pip))
                    pip.SetWithoutNotify(i < filled ? UICheckState.Checked : UICheckState.Unchecked);
            }
        }

        /// <summary>Jumps the bar and the trail to the current health without animation.</summary>
        public void SnapHealthDisplay()
        {
            trailPercent = healthPercent;
            trailHoldTime = 0f;
            if (hpTrail != null) hpTrail.Percent = healthPercent;
            hpDisplayPercent = healthPercent;
            ApplyHealthDisplay();
        }

        /// <summary>Writes the displayed health to the bar and the number (red at 30% or less).</summary>
        public void ApplyHealthDisplay()
        {
            if (hp != null) hp.Percent = hpDisplayPercent;
            if (txtHPCurrent == null) return;
            UIWidgetUtil.SetText(txtHPCurrent, UIWidgetUtil.Group(RoundHalfUp(hpDisplayPercent * healthMax)));
            txtHPCurrent.color = hpDisplayPercent <= 0.3f ? LowColor : NormalColor;
        }

        /// <summary>Per-frame heal fill and damage trail (called by Update).</summary>
        public void UpdateEffects(float deltaTime)
        {
            if (hpDisplayPercent < healthPercent)
            {
                hpDisplayPercent = Mathf.Min(
                    Mathf.LerpUnclamped(hpDisplayPercent, healthPercent, Mathf.Min(deltaTime * 3f, 1f)) + deltaTime * 0.05f,
                    healthPercent);
                ApplyHealthDisplay();
            }

            trailHoldTime = Mathf.Max(trailHoldTime - deltaTime, 0f);
            // The hold time is checked one frame ahead, so the trail starts one frame early.
            if (Mathf.Max(trailHoldTime - deltaTime, 0f) <= 0f && trailPercent != hpDisplayPercent)
            {
                trailPercent = Mathf.Max(trailPercent - deltaTime * 0.8f, hpDisplayPercent);
                if (hpTrail != null) hpTrail.Percent = trailPercent;
            }
        }

        private void Update()
        {
            UpdateEffects(Time.unscaledDeltaTime);
        }

        private static float SafeDivide(float a, float b) => b == 0f ? 0f : a / b;

        // Rounds halves away from zero (Mathf.RoundToInt rounds halves to even).
        private static int RoundHalfUp(float v) => Mathf.FloorToInt(v + 0.5f);
    }
}
