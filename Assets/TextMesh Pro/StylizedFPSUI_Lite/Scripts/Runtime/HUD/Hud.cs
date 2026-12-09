using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>
    /// In-game HUD: health / armor, ammo and weapon slots, crosshair and the low-health vignette.
    /// Call the public methods from your game code. Inside the demo (a <see cref="UIPageHost"/> in the scene, or Force Demo)
    /// the demo buttons and the background are shown; otherwise they are removed when the HUD opens.
    /// </summary>
    public class Hud : UIPage
    {
        private const string DemoPopupTitle = "LEAVE MATCH";
        private const string DemoPopupMessage = "Are you sure you want to leave the match?";
        private const string DemoToast = "Progress saved";

        [Header("Preview / demo values")]
        [SerializeField] private float demoHP = 175f;
        [SerializeField] private float demoMaxHP = 250f;
        [SerializeField] private float demoArmor = 75f;
        [SerializeField] private float demoMaxArmor = 100f;
        [SerializeField] private int demoMag = 30;
        [SerializeField] private int demoMagSize = 30;
        [SerializeField] private int demoReserve = 52;
        [SerializeField] private bool showDemoButtons = true;
        [Tooltip("Run the demo behaviour even without a UI Page Host in the scene.")]
        [SerializeField] private bool forceDemo;

        [Header("Parts")]
        [SerializeField] private Image imageBackgroundDim;
        [SerializeField] private Image imageBlackBG;
        [SerializeField] private Image lowHPVignette;
        [SerializeField] private HUDHealth hudHealth;
        [SerializeField] private HUDWeapon hudWeapon;
        [SerializeField] private HUDCrosshair hudCrosshair;

        [Header("Demo controls")]
        [SerializeField] private GameObject demoButtons;
        [SerializeField] private UIButton btnDemoDamage;
        [SerializeField] private UIButton btnDemoHeal;
        [SerializeField] private UIButton btnDemoFire;
        [SerializeField] private UIButton btnDemoPopup;
        [SerializeField] private UIButton btnDemoToast;
        [SerializeField] private UIButton btnDemoIcons;
        [SerializeField] private UIButton btnDemoFullVersion;

        private float lowHPAlpha;
        private float pulseTime;
        private bool snapNextHealth;

        // ───────── Accessors ─────────
        /// <summary>The health / armor widget.</summary>
        public HUDHealth Health => hudHealth;

        /// <summary>The weapon slots widget.</summary>
        public HUDWeapon Weapon => hudWeapon;

        /// <summary>The crosshair widget.</summary>
        public HUDCrosshair Crosshair => hudCrosshair;

        // ───────── Lifecycle ─────────
        public override void PreConstruct()
        {
            SetHealth(demoHP, demoMaxHP);
            if (hudHealth != null) hudHealth.SnapHealthDisplay();
            SetArmor(demoArmor, demoMaxArmor);
            SetAmmo(demoMag, demoMagSize, demoReserve);
            UIWidgetUtil.SetShown(demoButtons, showDemoButtons);
        }

        protected override void Awake()
        {
            base.Awake();
            Bind(btnDemoDamage, OnDemoDamage);
            Bind(btnDemoHeal, OnDemoHeal);
            Bind(btnDemoFire, OnDemoFire);
            Bind(btnDemoPopup, () => UINavigation.ShowUIConfirm(this, DemoPopupTitle, DemoPopupMessage));
            Bind(btnDemoToast, () => UINavigation.ShowUIToast(this, DemoToast, 3f));
            Bind(btnDemoIcons, () => UINavigation.OpenUIPage<IconPreviewFlat>(this, true));
            Bind(btnDemoFullVersion, () => UINavigation.OpenUIPage<FullVersionInfo>(this, true));
        }

        protected override void Construct()
        {
            if (UINavigation.Root == null && !forceDemo)
            {
                SetVis(imageBackgroundDim, false);
                SetVis(imageBlackBG, false);
                SetVis(demoButtons, false);
                snapNextHealth = true;
            }
            PlayAnim("AnimOpen");
        }

        private void Update()
        {
            UpdateHudEffects(Time.unscaledDeltaTime);
        }

        // ───────── Page ─────────
        /// <summary>Back does nothing on the HUD (it stays open); open your pause menu from your game code.</summary>
        public override bool HandleBack() => true;

        /// <summary>The HUD itself takes focus (no control is selected).</summary>
        public override void FocusDefault() => SetFocus(this);

        // ───────── Health / weapon / crosshair ─────────
        /// <summary>Sets health (the first call after opening outside the demo snaps without animation).</summary>
        public void SetHealth(float current, float max)
        {
            if (hudHealth == null) return;
            hudHealth.SetHealth(current, max);
            if (snapNextHealth)
            {
                hudHealth.SnapHealthDisplay();
                snapNextHealth = false;
            }
        }

        /// <summary>Sets armor (fills the armor pips).</summary>
        public void SetArmor(float current, float max)
        {
            if (hudHealth != null) hudHealth.SetArmor(current, max);
        }

        /// <summary>Sets the main weapon's magazine, magazine size and reserve ammo.</summary>
        public void SetAmmo(int mag, int magSize, int reserve)
        {
            if (hudWeapon != null) hudWeapon.SetAmmo(mag, magSize, reserve);
        }

        /// <summary>Kicks the crosshair open (call when the player shoots).</summary>
        public void Fire()
        {
            if (hudCrosshair != null) hudCrosshair.Fire();
        }

        /// <summary>Sets the resting crosshair spread (0..1), e.g. from movement or aiming.</summary>
        public void SetCrosshairSpread(float spread)
        {
            if (hudCrosshair != null) hudCrosshair.SetCrosshairSpread(spread);
        }

        // ───────── Per-frame effects ─────────
        /// <summary>Low-health vignette (called by Update): pulses while the shown health is 30% or less.</summary>
        public void UpdateHudEffects(float deltaTime)
        {
            float hpShown = hudHealth != null ? hudHealth.HPDisplayPercent : 1f;
            if (lowHPAlpha > 0.001f || hpShown <= 0.3f)
            {
                lowHPAlpha = Mathf.LerpUnclamped(lowHPAlpha, hpShown <= 0.3f ? 1f : 0f, Mathf.Min(deltaTime * 4f, 1f));
                pulseTime += deltaTime;
                SetOpacity(lowHPVignette, (Mathf.Sin(pulseTime * 5f) * 0.2f + 0.8f) * lowHPAlpha);
            }
        }

        // ───────── Demo buttons ─────────
        private void OnDemoDamage()
        {
            demoArmor = Mathf.Max(demoArmor - 25f, 0f);
            demoHP = Mathf.Max(demoHP - 30f, 0f);
            SetArmor(demoArmor, demoMaxArmor);
            SetHealth(demoHP, demoMaxHP);
        }

        private void OnDemoHeal()
        {
            demoHP = demoMaxHP;
            demoArmor = demoMaxArmor;
            SetArmor(demoArmor, demoMaxArmor);
            SetHealth(demoHP, demoMaxHP);
        }

        // Fires one round; with an empty magazine it reloads instead.
        private void OnDemoFire()
        {
            if (hudWeapon == null) return;
            if (hudWeapon.ConsumeAmmo(1)) Fire();
            else hudWeapon.Reload();
        }

        // ───────── Helpers ─────────
        private static void Bind(UIButton button, UnityAction action)
        {
            if (button == null) return;
            button.EndFocusLookOnPointerExit = true;   // demo buttons: no focus look left behind after a click
            button.onClick.AddListener(action);
        }

        private void PlayAnim(string clip)
        {
            if (Anims != null && Anims.Has(clip)) PlayAnimation(clip);
        }

        // Sets the render opacity. In edit mode only objects that already have a UIWidget are changed.
        private static void SetOpacity(Component c, float opacity)
        {
            if (c == null) return;
            if (Application.isPlaying || c.TryGetComponent(out UIWidget _)) UIWidget.SetOpacity(c, opacity);
        }

        private static void SetVis(Component c, bool shown)
        {
            if (c != null) SetVis(c.gameObject, shown);
        }

        private static void SetVis(GameObject go, bool shown)
        {
            if (go == null) return;
            if (go.TryGetComponent(out UIWidget w)) w.Visibility = shown ? UIVisibility.SelfHitTestInvisible : UIVisibility.Collapsed;
            else if (go.activeSelf != shown) go.SetActive(shown);
        }
    }
}
