using UnityEngine;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>Dynamic crosshair with fire spread.</summary>
    public class HUDCrosshair : UIUserWidget
    {
        [Header("Parts")]
        [SerializeField] private RectTransform chTop;
        [SerializeField] private RectTransform chBottom;
        [SerializeField] private RectTransform chLeft;
        [SerializeField] private RectTransform chRight;

        private float crosshairSpread;
        private float crosshairBaseSpread;
        private float crosshairApplied = -1f;

        private Vector2 topBase;
        private Vector2 bottomBase;
        private Vector2 leftBase;
        private Vector2 rightBase;

        /// <summary>Current spread (0..1) including the fire kick.</summary>
        public float CrosshairSpread => crosshairSpread;

        protected override void Awake()
        {
            base.Awake();
            if (chTop != null) topBase = chTop.anchoredPosition;
            if (chBottom != null) bottomBase = chBottom.anchoredPosition;
            if (chLeft != null) leftBase = chLeft.anchoredPosition;
            if (chRight != null) rightBase = chRight.anchoredPosition;
        }

        /// <summary>Kicks the crosshair open (+0.35 spread, max 1).</summary>
        public void Fire()
        {
            crosshairSpread = Mathf.Min(crosshairSpread + 0.35f, 1f);
        }

        /// <summary>Sets the resting spread (0..1) the crosshair returns to.</summary>
        public void SetCrosshairSpread(float spread)
        {
            crosshairBaseSpread = Mathf.Clamp01(spread);
        }

        /// <summary>Per-frame spread (called by Update).</summary>
        public void UpdateEffects(float deltaTime)
        {
            crosshairSpread = Mathf.LerpUnclamped(crosshairSpread, crosshairBaseSpread, Mathf.Min(deltaTime * 10f, 1f));
            if (Mathf.Abs(crosshairSpread - crosshairApplied) > 0.001f)
            {
                float offset = crosshairSpread * 24f + 8f;
                Translate(chTop, topBase, 0f, -offset);
                Translate(chBottom, bottomBase, 0f, offset);
                Translate(chLeft, leftBase, -offset, 0f);
                Translate(chRight, rightBase, offset, 0f);
                crosshairApplied = crosshairSpread;
            }
        }

        private void Update()
        {
            UpdateEffects(Time.unscaledDeltaTime);
        }

        // Render translation (x right, y down) on top of the layout position.
        private static void Translate(RectTransform rt, Vector2 basePos, float x, float y)
        {
            if (rt != null) rt.anchoredPosition = basePos + new Vector2(x, -y);
        }
    }
}
