using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>
    /// Reports the preferred size of a free-placement panel from its children, so it can sit in a
    /// UI Box or grow with a Content Size Fitter. Children keep their own anchors; children with a Content Size Fitter
    /// count with their preferred size. Children docked to a left / top (or right / bottom) edge add their offset.
    /// </summary>
    [ExecuteAlways]
    [DisallowMultipleComponent]
    [RequireComponent(typeof(RectTransform))]
    [AddComponentMenu("Stylized FPS UI Lite/Layout/UI Canvas Panel")]
    public class UICanvasPanel : UIBehaviour, ILayoutElement
    {
        private Vector2 desired;
        private Vector2 lastReported = new Vector2(-1f, -1f);

        public void CalculateLayoutInputHorizontal() => desired = Compute();
        public void CalculateLayoutInputVertical() => desired = Compute();
        public float minWidth => 0f;
        public float preferredWidth => desired.x;
        public float flexibleWidth => -1f;
        public float minHeight => 0f;
        public float preferredHeight => desired.y;
        public float flexibleHeight => -1f;
        public int layoutPriority => 1;

        // The children's layout components. The panel checks its children every frame (LateUpdate), and looking the
        // components up on every child every frame was most of that cost, so in play mode they are looked up once and
        // again when the children change. In edit mode they are looked up each time (components get added while editing).
        private struct Child
        {
            public RectTransform rect;
            public ILayoutIgnorer ignorer;
            public ContentSizeFitter fitter;
        }

        private readonly List<Child> children = new List<Child>();
        private bool childrenValid;

        /// <summary>Computes the desired size of the panel from its children.</summary>
        public Vector2 Compute()
        {
            var size = Vector2.zero;
            if (Application.isPlaying)
            {
                if (!childrenValid) CacheChildren();
                for (int i = 0; i < children.Count; i++)
                {
                    var c = children[i];
                    if (c.rect == null)
                    {
                        childrenValid = false;
                        continue;
                    }
                    Add(ref size, c.rect, c.ignorer, c.fitter);
                }
                return size;
            }

            var t = transform;
            for (int i = 0; i < t.childCount; i++)
            {
                if (!(t.GetChild(i) is RectTransform c)) continue;
                c.TryGetComponent(out ILayoutIgnorer ig);
                c.TryGetComponent(out ContentSizeFitter fit);
                Add(ref size, c, ig, fit);
            }
            return size;
        }

        private void CacheChildren()
        {
            children.Clear();
            var t = transform;
            for (int i = 0; i < t.childCount; i++)
            {
                if (!(t.GetChild(i) is RectTransform c)) continue;
                c.TryGetComponent(out ILayoutIgnorer ig);
                c.TryGetComponent(out ContentSizeFitter fit);
                children.Add(new Child { rect = c, ignorer = ig, fitter = fit });
            }
            childrenValid = true;
        }

        private void OnTransformChildrenChanged() => childrenValid = false;

        // Grows size to hold one child.
        private static void Add(ref Vector2 size, RectTransform c, ILayoutIgnorer ig, ContentSizeFitter fit)
        {
            if (!c.gameObject.activeSelf) return;
            if (ig != null && !(ig is Object o && o == null) && ig.ignoreLayout) return;
            Vector2 anchorMin = c.anchorMin, anchorMax = c.anchorMax;
            for (int axis = 0; axis < 2; axis++)
            {
                bool stretched = !Mathf.Approximately(anchorMin[axis], anchorMax[axis]);
                bool auto = fit != null && (axis == 0 ? fit.horizontalFit : fit.verticalFit) == ContentSizeFitter.FitMode.PreferredSize;
                float s;
                if (auto) s = LayoutUtility.GetPreferredSize(c, axis);
                else if (stretched) s = 0f; // stretched children follow the panel (their margins are usually 0)
                else s = c.sizeDelta[axis];
                bool docked = !stretched && (Mathf.Approximately(anchorMin[axis], 0f) || Mathf.Approximately(anchorMin[axis], 1f));
                float off = docked ? Mathf.Abs(c.anchoredPosition[axis]) : 0f;
                size[axis] = Mathf.Max(size[axis], s + off);
            }
        }

        private void LateUpdate()
        {
            // tell the parent layout when the content changed size
            var d = Compute();
            if ((d - lastReported).sqrMagnitude < 0.01f) return;
            lastReported = d;
            desired = d;
            var rt = (RectTransform)transform;
            LayoutRebuilder.MarkLayoutForRebuild(rt);
            if (rt.parent is RectTransform parent && parent.GetComponent<ILayoutGroup>() != null)
                LayoutRebuilder.MarkLayoutForRebuild(parent);
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            childrenValid = false;
            desired = Compute();
        }
    }
}
