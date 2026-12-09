using UnityEngine;
using UnityEngine.UI;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>
    /// Rounded rectangle drawn as a mesh, with an optional outline.
    /// The fill uses Graphic.color; the outline has its own color (opacity included) and width.
    /// </summary>
    [ExecuteAlways]
    [RequireComponent(typeof(CanvasRenderer))]
    [AddComponentMenu("Stylized FPS UI Lite/Controls/UI Rounded Rect")]
    public class UIRoundedRect : MaskableGraphic, ILayoutElement
    {
        [Tooltip("Corner radius in pixels (top-left, top-right, bottom-right, bottom-left).")]
        [SerializeField] private Vector4 cornerRadii = new Vector4(6, 6, 6, 6);
        [SerializeField] private Color outlineColor = new Color(0, 0, 0, 0);
        [SerializeField, Min(0f)] private float outlineWidth;
        [SerializeField, Range(1, 16)] private int cornerSegments = 6;
        [Tooltip("Desired size reported to layout panels.")]
        [SerializeField] private Vector2 desiredSize = new Vector2(32, 32);

        public Color OutlineColor
        {
            get => outlineColor;
            set
            {
                outlineColor = value;
                SetVerticesDirty();
            }
        }

        public float OutlineWidth
        {
            get => outlineWidth;
            set
            {
                outlineWidth = Mathf.Max(0f, value);
                SetVerticesDirty();
            }
        }

        public Vector4 CornerRadii
        {
            get => cornerRadii;
            set
            {
                cornerRadii = value;
                SetVerticesDirty();
            }
        }

        // ILayoutElement: report the desired size as the preferred size.
        public void CalculateLayoutInputHorizontal() { }
        public void CalculateLayoutInputVertical() { }
        public float minWidth => 0f;
        public float preferredWidth => desiredSize.x;
        public float flexibleWidth => -1f;
        public float minHeight => 0f;
        public float preferredHeight => desiredSize.y;
        public float flexibleHeight => -1f;
        public int layoutPriority => 0;

        private static readonly Vector2[] Centers = new Vector2[4];

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            Rect r = GetPixelAdjustedRect();
            if (r.width <= 0f || r.height <= 0f) return;

            float maxR = Mathf.Min(r.width, r.height) * 0.5f;
            // order: top-left, top-right, bottom-right, bottom-left (cornerRadii X, Y, Z, W)
            float[] rad =
            {
                Mathf.Clamp(cornerRadii.x, 0f, maxR), Mathf.Clamp(cornerRadii.y, 0f, maxR),
                Mathf.Clamp(cornerRadii.z, 0f, maxR), Mathf.Clamp(cornerRadii.w, 0f, maxR),
            };

            var outer = BuildRing(r, rad, 0f);
            Color32 fill = color;
            if (fill.a > 0)
            {
                Vector2 c = r.center;
                int ci = vh.currentVertCount;
                vh.AddVert(c, fill, Vector2.zero);
                float inset = outlineWidth > 0f && outlineColor.a > 0f ? outlineWidth * 0.5f : 0f;
                var ring = inset > 0f ? BuildRing(r, rad, inset) : outer;
                int start = vh.currentVertCount;
                for (int i = 0; i < ring.Length; i++) vh.AddVert(ring[i], fill, Vector2.zero);
                for (int i = 0; i < ring.Length; i++)
                    vh.AddTriangle(ci, start + i, start + (i + 1) % ring.Length);
            }

            if (outlineWidth > 0f && outlineColor.a > 0f)
            {
                // The outline keeps its own opacity (a clear fill still shows the outline, like a focus ring).
                Color32 oc = outlineColor;
                var inner = BuildRing(r, rad, outlineWidth);
                int o0 = vh.currentVertCount;
                for (int i = 0; i < outer.Length; i++) vh.AddVert(outer[i], oc, Vector2.zero);
                int i0 = vh.currentVertCount;
                for (int i = 0; i < inner.Length; i++) vh.AddVert(inner[i], oc, Vector2.zero);
                int n = outer.Length;
                for (int i = 0; i < n; i++)
                {
                    int j = (i + 1) % n;
                    vh.AddTriangle(o0 + i, o0 + j, i0 + j);
                    vh.AddTriangle(o0 + i, i0 + j, i0 + i);
                }
            }
        }

        private Vector2[] BuildRing(Rect r, float[] rad, float inset)
        {
            int seg = Mathf.Max(1, cornerSegments);
            var pts = new Vector2[4 * (seg + 1)];
            float xMin = r.xMin + inset, xMax = r.xMax - inset, yMin = r.yMin + inset, yMax = r.yMax - inset;
            // Unity y is up: top-left = (xMin, yMax)
            float[] rr = new float[4];
            for (int i = 0; i < 4; i++) rr[i] = Mathf.Max(0f, rad[i] - inset);
            Centers[0] = new Vector2(xMin + rr[0], yMax - rr[0]);
            Centers[1] = new Vector2(xMax - rr[1], yMax - rr[1]);
            Centers[2] = new Vector2(xMax - rr[2], yMin + rr[2]);
            Centers[3] = new Vector2(xMin + rr[3], yMin + rr[3]);
            float[] startAngle = { 180f, 90f, 0f, 270f };
            int k = 0;
            for (int c = 0; c < 4; c++)
            {
                for (int s = 0; s <= seg; s++)
                {
                    float a = (startAngle[c] - 90f * s / seg) * Mathf.Deg2Rad;
                    pts[k++] = Centers[c] + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * rr[c];
                }
            }
            return pts;
        }
    }
}
