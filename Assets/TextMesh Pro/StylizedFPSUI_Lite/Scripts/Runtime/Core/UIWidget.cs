using UnityEngine;
using UnityEngine.UI;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>
    /// Visibility mode and Render Opacity for any UI object.
    /// Collapsed deactivates the object, Hidden keeps its layout space but draws nothing,
    /// HitTestInvisible lets clicks pass through, Render Opacity fades the object and its children.
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CanvasGroup))]
    [AddComponentMenu("Stylized FPS UI Lite/Core/UI Widget")]
    public class UIWidget : MonoBehaviour
    {
        [SerializeField] private UIVisibility visibility = UIVisibility.Visible;
        [SerializeField, Range(0f, 1f)] private float renderOpacity = 1f;

        private CanvasGroup group;

        public UIVisibility Visibility
        {
            get => visibility;
            set
            {
                visibility = value;
                Apply();
            }
        }

        public float RenderOpacity
        {
            get => renderOpacity;
            set
            {
                renderOpacity = Mathf.Clamp01(value);
                ApplyGroup();
            }
        }

        public bool IsVisible => visibility != UIVisibility.Collapsed && visibility != UIVisibility.Hidden;

        /// <summary>Returns the object's UIWidget, adding one when missing (play mode).</summary>
        public static UIWidget Of(GameObject go)
        {
            if (go == null) return null;
            if (!go.TryGetComponent(out UIWidget w)) w = go.AddComponent<UIWidget>();
            return w;
        }

        public static UIWidget Of(Component c) => c == null ? null : Of(c.gameObject);

        public static void SetVisibility(Component c, UIVisibility v)
        {
            if (c != null) Of(c).Visibility = v;
        }

        public static void SetVisibility(GameObject go, UIVisibility v)
        {
            if (go != null) Of(go).Visibility = v;
        }

        public static void SetOpacity(Component c, float opacity)
        {
            if (c != null) Of(c).RenderOpacity = opacity;
        }

        public static UIVisibility GetVisibility(GameObject go)
        {
            if (go == null) return UIVisibility.Collapsed;
            if (go.TryGetComponent(out UIWidget w)) return w.visibility;
            return go.activeSelf ? UIVisibility.Visible : UIVisibility.Collapsed;
        }

        public void Apply()
        {
            bool active = visibility != UIVisibility.Collapsed;
            if (gameObject.activeSelf != active) gameObject.SetActive(active);
            ApplyGroup();
            if (TryGetComponent(out Graphic g))
            {
                if (visibility == UIVisibility.SelfHitTestInvisible) g.raycastTarget = false;
            }
        }

        private void ApplyGroup()
        {
            if (group == null && !TryGetComponent(out group)) return;
            group.alpha = visibility == UIVisibility.Hidden ? 0f : renderOpacity;
            group.blocksRaycasts = visibility != UIVisibility.Hidden && visibility != UIVisibility.HitTestInvisible;
        }

        private void Awake() => ApplyGroup();
        private void OnEnable() => ApplyGroup();

#if UNITY_EDITOR
        private void OnValidate()
        {
            renderOpacity = Mathf.Clamp01(renderOpacity);
            ApplyGroup();
        }
#endif
    }
}
