using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>
    /// Owns the page stack: opens pages with a short fade / slide, closes them with Back (Escape / B),
    /// shows confirm popups and toasts, and gives keyboard focus to the top page.
    /// Put one on a full-screen object of your UI canvas (the demo uses LiteRoot).
    /// </summary>
    [DisallowMultipleComponent]
    [AddComponentMenu("Stylized FPS UI Lite/Navigation/UI Page Host")]
    public class UIPageHost : MonoBehaviour
    {
        [SerializeField] private RectTransform pageLayer;
        [SerializeField] private RectTransform toastLayer;
        [SerializeField] private UIPageLibrary library;
        [Tooltip("Objects that stop receiving clicks while a page is open (e.g. the screen list behind the pages).")]
        [SerializeField] private List<GameObject> rootControls = new List<GameObject>();
        [Tooltip("Focused when no page is open.")]
        [SerializeField] private GameObject rootDefaultFocus;
        [SerializeField] private bool handleBackKey = true;
        [SerializeField] private float openSpeed = 4.5f;
        [SerializeField] private float closeSpeed = 6.5f;
        [SerializeField] private float slideDistance = 30f;

        public UnityEvent onStackChanged = new UnityEvent();

        private readonly List<UIUserWidget> stack = new List<UIUserWidget>();
        private UIUserWidget transitionPage;
        private float transitionAlpha = 1f;
        private bool transitionIsPopup;
        private UIUserWidget closingPage;
        private float closeAlpha;
        private readonly Dictionary<Selectable, Navigation> blockedNavigation = new Dictionary<Selectable, Navigation>();

        public static UIPageHost Instance { get; private set; }

        public UIPageLibrary Library => library;
        public int PageCount => stack.Count;
        public UIUserWidget TopPage => stack.Count > 0 ? stack[stack.Count - 1] : null;
        public IReadOnlyList<UIUserWidget> Pages => stack;

        private void OnEnable()
        {
            Instance = this;
        }

        private void OnDisable()
        {
            if (Instance == this) Instance = null;
        }

        private void Start()
        {
            UpdateRootInput();
            Invoke(nameof(FocusTopOrRoot), 0.2f);
        }

        // ───────── Pages ─────────
        public T OpenPage<T>(bool keepPreviousVisible = false) where T : UIUserWidget
        {
            var prefab = library != null ? library.Get<T>() : null;
            if (prefab == null)
            {
                Debug.LogWarning($"[UIPageHost] No page of type {typeof(T).Name} in the page library.", this);
                return null;
            }
            return (T)OpenPage(prefab, keepPreviousVisible);
        }

        public UIUserWidget OpenPage(UIUserWidget prefab, bool keepPreviousVisible = false)
        {
            if (prefab == null) return null;
            if (stack.Count > 0)
                UIWidget.SetVisibility(TopPage.gameObject, keepPreviousVisible ? UIVisibility.HitTestInvisible : UIVisibility.Collapsed);

            var layer = pageLayer != null ? pageLayer : (RectTransform)transform;
            var page = Instantiate(prefab, layer, false);
            page.name = prefab.name;
            Stretch(page.RectTransform);
            if (layer.GetComponent<UIPanel>() != null)
            {
                // a layout panel as page layer: let the page fill it
                if (!page.TryGetComponent(out UISlot slot)) slot = page.gameObject.AddComponent<UISlot>();
                slot.HorizontalAlignment = UIHAlign.Fill;
                slot.VerticalAlignment = UIVAlign.Fill;
                slot.Padding = UIMargin.Zero;
            }
            stack.Add(page);
            FinishTransition();
            UIWidget.SetOpacity(page, 0f);
            transitionPage = page;
            transitionAlpha = 0f;
            transitionIsPopup = keepPreviousVisible;
            if (page is UIPage p) p.OnOpened();
            UpdateRootInput();
            FocusTopOrRoot();
            onStackChanged.Invoke();
            return page;
        }

        public void GoBack()
        {
            if (stack.Count == 0) return;
            var top = TopPage;
            if (top is UIPage page && page.HandleBack()) return;
            BeginClosePage(top);
            stack.RemoveAt(stack.Count - 1);
            if (stack.Count > 0) UIWidget.SetVisibility(TopPage.gameObject, UIVisibility.SelfHitTestInvisible);
            UpdateRootInput();
            FocusTopOrRoot();
            onStackChanged.Invoke();
        }

        /// <summary>Closes a specific page (and everything above it).</summary>
        public void ClosePage(UIUserWidget page)
        {
            int i = stack.IndexOf(page);
            if (i < 0) return;
            while (stack.Count > i)
            {
                var top = TopPage;
                stack.RemoveAt(stack.Count - 1);
                if (top == page) BeginClosePage(top);
                else Remove(top);
            }
            if (stack.Count > 0) UIWidget.SetVisibility(TopPage.gameObject, UIVisibility.SelfHitTestInvisible);
            UpdateRootInput();
            FocusTopOrRoot();
            onStackChanged.Invoke();
        }

        public void CloseAllPages()
        {
            FinishTransition();
            foreach (var p in stack) Remove(p);
            stack.Clear();
            if (closingPage != null) Remove(closingPage);
            closingPage = null;
            UpdateRootInput();
            FocusTopOrRoot();
            onStackChanged.Invoke();
        }

        public ConfirmDialog ShowConfirm(string title, string message)
        {
            var prefab = library != null ? library.ConfirmDialogPrefab : null;
            if (prefab == null) return null;
            var dlg = (ConfirmDialog)OpenPage(prefab, true);
            dlg.Setup(title, message);
            return dlg;
        }

        public Toast ShowToast(string message, float duration = 3f)
        {
            var prefab = library != null ? library.ToastPrefab : null;
            if (prefab == null || toastLayer == null) return null;
            var t = Instantiate(prefab, toastLayer, false);
            var slot = t.GetComponent<UISlot>();
            if (slot == null) slot = t.gameObject.AddComponent<UISlot>();
            slot.HorizontalAlignment = UIHAlign.Left;
            slot.VerticalAlignment = UIVAlign.Fill;
            slot.Padding = new UIMargin(0, 0, 0, 8);
            t.Show(message, duration > 0f ? duration : 3f);
            return t;
        }

        // ───────── Focus / input ─────────
        public void FocusTopOrRoot()
        {
            if (stack.Count > 0)
            {
                if (TopPage is UIPage p) p.FocusDefault();
                else TopPage.FocusFirstSelectable();
            }
            else if (rootDefaultFocus != null)
            {
                UIUserWidget.SetFocus(rootDefaultFocus);
            }
        }

        private void UpdateRootInput()
        {
            var v = stack.Count > 0 ? UIVisibility.HitTestInvisible : UIVisibility.SelfHitTestInvisible;
            foreach (var go in rootControls)
                if (go != null) UIWidget.SetVisibility(go, v);
            UpdateNavigationBlock();
        }

        // Only the top page can be reached with the arrow keys: controls behind it (the root controls,
        // pages under a popup, a page that is closing) get Navigation None until they are on top again.
        private void UpdateNavigationBlock()
        {
            foreach (var kv in blockedNavigation)
                if (kv.Key != null) kv.Key.navigation = kv.Value;
            blockedNavigation.Clear();
            if (stack.Count == 0) return;
            foreach (var go in rootControls) BlockNavigation(go);
            for (int i = 0; i < stack.Count - 1; i++)
                if (stack[i] != null) BlockNavigation(stack[i].gameObject);
            if (closingPage != null) BlockNavigation(closingPage.gameObject);
        }

        private void BlockNavigation(GameObject root)
        {
            if (root == null) return;
            foreach (var s in root.GetComponentsInChildren<Selectable>(true))
            {
                if (blockedNavigation.ContainsKey(s)) continue;
                blockedNavigation[s] = s.navigation;
                var nav = s.navigation;
                nav.mode = Navigation.Mode.None;
                s.navigation = nav;
            }
        }


        private void Update()
        {
            UpdatePageTransition(Time.unscaledDeltaTime);
            // Escape / B while typing only ends the typing, and on an open dropdown list only closes the list. The field
            // may have done that already this frame, so its state at the end of the last frame counts too.
            if (handleBackKey && UIInputDevice.BackDown && !fieldTookBack && !FieldTakesBack()) GoBack();
        }

        private bool fieldTookBack;

        private void LateUpdate() => fieldTookBack = FieldTakesBack();

        // A text field being edited or an open dropdown list handles Escape / B itself.
        private static bool FieldTakesBack()
        {
            var es = UnityEngine.EventSystems.EventSystem.current;
            var sel = es != null ? es.currentSelectedGameObject : null;
            if (sel == null) return false;
            if (sel.TryGetComponent(out TMPro.TMP_InputField field) && field.isFocused) return true;
            var dropdown = sel.GetComponentInParent<TMPro.TMP_Dropdown>();
            return dropdown != null && dropdown.IsExpanded;
        }

        // ───────── Transitions ─────────
        private void UpdatePageTransition(float dt)
        {
            if (transitionPage != null && transitionAlpha < 1f)
            {
                transitionAlpha = Mathf.Min(transitionAlpha + dt * openSpeed, 1f);
                float e = 1f - (1f - transitionAlpha) * (1f - transitionAlpha);
                UIWidget.SetOpacity(transitionPage, e);
                if (!transitionIsPopup)
                    transitionPage.RectTransform.anchoredPosition = new Vector2(0f, -(1f - e) * slideDistance);
            }

            if (closingPage != null)
            {
                closeAlpha -= dt * closeSpeed;
                UIWidget.SetOpacity(closingPage, Mathf.Max(closeAlpha, 0f));
                if (closeAlpha <= 0f)
                {
                    Remove(closingPage);
                    closingPage = null;
                }
            }
        }

        private void FinishTransition()
        {
            if (transitionPage == null) return;
            UIWidget.SetOpacity(transitionPage, 1f);
            transitionPage.RectTransform.anchoredPosition = Vector2.zero;
            transitionPage.transform.localScale = Vector3.one;
            transitionAlpha = 1f;
        }

        private void BeginClosePage(UIUserWidget page)
        {
            if (closingPage != null) Remove(closingPage);
            if (page == transitionPage) FinishTransition();
            closingPage = page;
            closeAlpha = 1f;
            UIWidget.SetVisibility(page.gameObject, UIVisibility.HitTestInvisible);
        }

        private static void Remove(UIUserWidget page)
        {
            if (page == null) return;
            if (page is UIPage p) p.OnClosing();
            Destroy(page.gameObject);
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            rt.localScale = Vector3.one;
        }
    }
}
