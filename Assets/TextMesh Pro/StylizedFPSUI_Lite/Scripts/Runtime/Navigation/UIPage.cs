using UnityEngine;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>
    /// A full screen or popup opened through <see cref="UINavigation"/>.
    /// Override <see cref="HandleBack"/> to consume Back, and <see cref="FocusDefault"/> to pick the
    /// object that gets keyboard focus when the page opens or comes back to the top.
    /// </summary>
    public class UIPage : UIUserWidget
    {
        [Tooltip("Selected when the page gets focus. Empty = first interactable control.")]
        [SerializeField] protected GameObject defaultFocus;

        /// <summary>The widget that opened this page (when opened without a page host).</summary>
        public Component OpenedFrom { get; set; }

        /// <summary>Return true when the page handled Back itself (the page then stays open).</summary>
        public virtual bool HandleBack() => false;

        /// <summary>Gives keyboard focus to the page's default control.</summary>
        public virtual void FocusDefault()
        {
            if (defaultFocus != null && defaultFocus.activeInHierarchy) SetFocus(defaultFocus);
            else FocusFirstSelectable();
        }

        /// <summary>Called by the host right after the page was opened.</summary>
        public virtual void OnOpened() { }

        /// <summary>Called by the host right before the page is removed.</summary>
        public virtual void OnClosing() { }
    }
}
