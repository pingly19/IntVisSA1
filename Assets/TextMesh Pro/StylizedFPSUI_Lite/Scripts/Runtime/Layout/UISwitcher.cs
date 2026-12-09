using UnityEngine;
using UnityEngine.Events;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>
    /// Shows one child at a time. The other children are deactivated.
    /// Children are aligned like an <see cref="UIOverlay"/> (default: fill).
    /// </summary>
    [AddComponentMenu("Stylized FPS UI Lite/Layout/UI Switcher")]
    public class UISwitcher : UIOverlay
    {
        [SerializeField, Min(0)] private int activeIndex;

        [System.Serializable]
        public class IndexEvent : UnityEvent<int> { }

        public IndexEvent onActiveIndexChanged = new IndexEvent();

        protected override UIHAlign DefaultHAlign => UIHAlign.Fill;
        protected override UIVAlign DefaultVAlign => UIVAlign.Fill;

        public int ActiveIndex
        {
            get => activeIndex;
            set => SetActiveIndex(value);
        }

        public int Count => transform.childCount;

        public GameObject ActiveWidget =>
            activeIndex >= 0 && activeIndex < transform.childCount ? transform.GetChild(activeIndex).gameObject : null;

        public GameObject GetWidget(int index) =>
            index >= 0 && index < transform.childCount ? transform.GetChild(index).gameObject : null;

        public void SetActiveWidget(GameObject child)
        {
            if (child != null && child.transform.parent == transform)
                SetActiveIndex(child.transform.GetSiblingIndex());
        }

        public void SetActiveIndex(int index)
        {
            index = Mathf.Clamp(index, 0, Mathf.Max(0, transform.childCount - 1));
            bool changed = index != activeIndex;
            activeIndex = index;
            ApplyActive();
            if (changed && Application.isPlaying) onActiveIndexChanged.Invoke(activeIndex);
        }

        private void ApplyActive()
        {
            for (int i = 0; i < transform.childCount; i++)
            {
                var go = transform.GetChild(i).gameObject;
                bool on = i == activeIndex;
                if (go.activeSelf != on) go.SetActive(on);
            }
            SetDirty();
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            ApplyActive();
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            base.OnValidate();
            activeIndex = Mathf.Clamp(activeIndex, 0, Mathf.Max(0, transform.childCount - 1));
            // Activating objects is not allowed inside OnValidate.
            UnityEditor.EditorApplication.delayCall += () =>
            {
                if (this != null) ApplyActive();
            };
        }
#endif
    }
}
