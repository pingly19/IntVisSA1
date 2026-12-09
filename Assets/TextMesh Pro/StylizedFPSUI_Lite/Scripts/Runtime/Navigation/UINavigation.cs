using UnityEngine;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>
    /// Static entry points for opening and closing pages.
    /// With a <see cref="UIPageHost"/> in the scene the host's stack is used; without one, pages are
    /// added to the caller's canvas and Back simply removes them.
    /// </summary>
    public static class UINavigation
    {
        public static UIPageHost Root => UIPageHost.Instance;

        public static T OpenUIPage<T>(Component caller, bool keepPreviousVisible = false) where T : UIUserWidget
        {
            var host = Root;
            if (host != null) return host.OpenPage<T>(keepPreviousVisible);
            Debug.LogWarning($"[UINavigation] No UI Page Host in the scene; use OpenUIPage(caller, prefab) to open {typeof(T).Name}.");
            return null;
        }

        public static UIUserWidget OpenUIPage(Component caller, UIUserWidget prefab, bool keepPreviousVisible = false)
        {
            var host = Root;
            if (host != null) return host.OpenPage(prefab, keepPreviousVisible);
            if (prefab == null) return null;
            var parent = FindCanvas(caller);
            var page = Object.Instantiate(prefab, parent, false);
            Stretch(page.RectTransform);
            page.transform.SetAsLastSibling();
            if (page is UIPage p)
            {
                p.OpenedFrom = caller;
                p.OnOpened();
                p.FocusDefault();
            }
            return page;
        }

        public static void UIGoBack(Component caller)
        {
            var host = Root;
            if (host != null)
            {
                host.GoBack();
                return;
            }
            if (caller == null) return;
            var page = caller.GetComponentInParent<UIPage>();
            Component from = page != null ? page.OpenedFrom : null;
            Object.Destroy(page != null ? page.gameObject : caller.gameObject);
            if (from != null && from.TryGetComponent(out UIPage prev)) prev.FocusDefault();
        }

        public static void CloseAllUIPages(Component caller)
        {
            var host = Root;
            if (host != null) host.CloseAllPages();
            else if (caller != null) Object.Destroy(caller.gameObject);
        }

        public static Toast ShowUIToast(Component caller, string message, float duration = 3f)
        {
            var host = Root;
            return host != null ? host.ShowToast(message, duration) : null;
        }

        public static ConfirmDialog ShowUIConfirm(Component caller, string title, string message)
        {
            var host = Root;
            return host != null ? host.ShowConfirm(title, message) : null;
        }

        /// <summary>Opens a confirm dialog without a page host (added to the caller's canvas).</summary>
        public static ConfirmDialog ShowUIConfirm(Component caller, ConfirmDialog prefab, string title, string message)
        {
            var host = Root;
            if (host != null) return host.ShowConfirm(title, message);
            var dlg = (ConfirmDialog)OpenUIPage(caller, prefab, true);
            if (dlg != null) dlg.Setup(title, message);
            return dlg;
        }

        private static Transform FindCanvas(Component caller)
        {
            Canvas c = caller != null ? caller.GetComponentInParent<Canvas>() : null;
            if (c != null) c = c.rootCanvas;
            if (c == null) c = Object.FindAnyObjectByType<Canvas>();
            return c != null ? c.transform : null;
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }
    }
}
