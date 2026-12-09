using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>
    /// Base class of every widget script in the kit.
    /// <see cref="PreConstruct"/> applies inspector values to the children and also runs in edit mode,
    /// <see cref="Construct"/> runs once before the first frame the widget is active.
    /// </summary>
    public abstract class UIUserWidget : MonoBehaviour
    {
        private UIAnimations anims;
        private bool constructed;

        public UIAnimations Anims
        {
            get
            {
                if (anims == null) TryGetComponent(out anims);
                return anims;
            }
        }

        public RectTransform RectTransform => (RectTransform)transform;

        /// <summary>Applies the inspector values to the children (edit mode and play mode).</summary>
        public virtual void PreConstruct() { }

        /// <summary>Runs once, the first time the widget becomes active in play mode.</summary>
        protected virtual void Construct() { }

        protected virtual void Awake()
        {
            PreConstruct();
        }

        protected virtual void OnEnable()
        {
            EnsureConstructed();
        }

        /// <summary>Runs <see cref="Construct"/> now if it has not run yet (safe to call on inactive widgets).</summary>
        public void EnsureConstructed()
        {
            if (constructed || !Application.isPlaying) return;
            constructed = true;
            Construct();
        }

        // ───────── Animation helpers ─────────
        public void PlayAnimation(string clip, float startAtTime = 0f, int loops = 1, UIAnimPlayMode mode = UIAnimPlayMode.Forward, float speed = 1f)
        {
            if (Anims != null) Anims.Play(clip, startAtTime, loops, mode, speed);
        }

        public void PlayAnimationReverse(string clip)
        {
            if (Anims != null) Anims.PlayReverse(clip);
        }

        public void StopAnimation(string clip)
        {
            if (Anims != null) Anims.Stop(clip);
        }

        public void StopAllAnimations()
        {
            if (Anims != null) Anims.StopAll();
        }

        public bool IsAnimationPlaying(string clip) => Anims != null && Anims.IsPlaying(clip);

        // ───────── Visibility helpers ─────────
        public UIVisibility Visibility
        {
            get => UIWidget.GetVisibility(gameObject);
            set => UIWidget.SetVisibility(gameObject, value);
        }

        public float RenderOpacity
        {
            get => TryGetComponent(out UIWidget w) ? w.RenderOpacity : 1f;
            set => UIWidget.SetOpacity(this, value);
        }

        /// <summary>Removes the widget.</summary>
        public void RemoveFromParent()
        {
            if (Application.isPlaying) Destroy(gameObject);
            else DestroyImmediate(gameObject);
        }

        /// <summary>Selects a UI object for keyboard navigation.</summary>
        public static void SetFocus(GameObject target)
        {
            var es = EventSystem.current;
            if (es == null || target == null) return;
            if (es.currentSelectedGameObject == target) return;
            es.SetSelectedGameObject(target);
        }

        public static void SetFocus(Component target)
        {
            if (target != null) SetFocus(target.gameObject);
        }

        /// <summary>True when the selected object is this widget or one of its children.</summary>
        public bool HasFocusedDescendants()
        {
            var es = EventSystem.current;
            var sel = es != null ? es.currentSelectedGameObject : null;
            return sel != null && sel.transform.IsChildOf(transform);
        }

        /// <summary>Selects the first interactable Selectable under this widget.</summary>
        public bool FocusFirstSelectable()
        {
            var all = GetComponentsInChildren<Selectable>(false);
            foreach (var s in all)
            {
                if (s.IsInteractable() && s.navigation.mode != Navigation.Mode.None)
                {
                    SetFocus(s.gameObject);
                    return true;
                }
            }
            return false;
        }

#if UNITY_EDITOR
        protected virtual void OnValidate()
        {
            // Activating / deactivating objects is not allowed during OnValidate.
            UnityEditor.EditorApplication.delayCall += () =>
            {
                if (this == null) return;
                // Prefab assets cannot spawn or destroy children while the game is playing.
                if (Application.isPlaying && !gameObject.scene.IsValid()) return;
                PreConstruct();
            };
        }
#endif
    }
}
