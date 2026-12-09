using System.Collections.Generic;
using UnityEngine;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>
    /// List of page prefabs, so code can open a page by type: <c>UINavigation.OpenUIPage&lt;FullVersionInfo&gt;(this)</c>.
    /// Create one with Create > Stylized FPS UI > Page Library and assign it to the UI Page Host.
    /// </summary>
    [CreateAssetMenu(menuName = "Stylized FPS UI/Page Library", fileName = "UIPageLibrary")]
    public class UIPageLibrary : ScriptableObject
    {
        [SerializeField] private List<UIUserWidget> pages = new List<UIUserWidget>();
        [SerializeField] private ConfirmDialog confirmDialog;
        [SerializeField] private Toast toast;

        public IReadOnlyList<UIUserWidget> Pages => pages;
        public ConfirmDialog ConfirmDialogPrefab => confirmDialog;
        public Toast ToastPrefab => toast;

        public T Get<T>() where T : UIUserWidget
        {
            foreach (var p in pages)
                if (p is T t) return t;
            if (confirmDialog is T c) return c;
            return null;
        }

        public UIUserWidget Get(System.Type type)
        {
            foreach (var p in pages)
                if (p != null && type.IsInstanceOfType(p)) return p;
            return null;
        }
    }
}
