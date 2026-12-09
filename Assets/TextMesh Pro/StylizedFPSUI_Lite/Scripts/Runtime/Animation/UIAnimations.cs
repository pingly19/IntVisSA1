using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Indigolay.StylizedFPSUI.Lite
{
    public enum UIAnimProperty
    {
        /// <summary>UIWidget render opacity (fades children too). Curve X.</summary>
        RenderOpacity,
        /// <summary>Graphic color. Curves X, Y, Z, W = R, G, B, A (empty curve = keep).</summary>
        Color,
        /// <summary>localScale. Curves X, Y.</summary>
        Scale,
        /// <summary>Rotation in degrees, clockwise. Curve X.</summary>
        Angle,
        /// <summary>anchoredPosition. Curves X, Y.</summary>
        AnchoredPosition,
        /// <summary>sizeDelta. Curves X, Y.</summary>
        SizeDelta,
        /// <summary>UISlot padding. Curves X, Y, Z, W = Left, Top, Right, Bottom.</summary>
        SlotPadding,
        /// <summary>UIProgressBar percent. Curve X.</summary>
        ProgressPercent,
        /// <summary>Material float named Parameter on the Graphic (instanced at runtime). Curve X.</summary>
        MaterialFloat,
        /// <summary>UIWidget visibility (curve value = UIVisibility index, stepped). Curve X.</summary>
        Visibility,
        /// <summary>Tint of the target's child graphics (button / border content color). Curves X, Y, Z, W = R, G, B, A.</summary>
        ContentColor,
    }

    public enum UIAnimPlayMode
    {
        Forward,
        Reverse,
        PingPong,
    }

    [Serializable]
    public class UIAnimTrack
    {
        public Transform target;
        public UIAnimProperty property;
        [Tooltip("Material property name (MaterialFloat tracks).")]
        public string parameter;
        public AnimationCurve x = new AnimationCurve();
        public AnimationCurve y = new AnimationCurve();
        public AnimationCurve z = new AnimationCurve();
        public AnimationCurve w = new AnimationCurve();

        public bool Touches(UIAnimTrack o) => o.target == target && o.property == property && o.parameter == parameter;
    }

    [Serializable]
    public class UIAnimClip
    {
        public string name;
        [Min(0f)] public float duration = 0.25f;
        public List<UIAnimTrack> tracks = new List<UIAnimTrack>();
    }

    /// <summary>
    /// Keyframed UI animations played from code.
    /// Runs on unscaled time, so menus keep animating while the game is paused.
    /// Edit clip timing and curves in the inspector.
    /// </summary>
    [AddComponentMenu("Stylized FPS UI Lite/Animation/UI Animations")]
    public class UIAnimations : MonoBehaviour
    {
        [SerializeField] private List<UIAnimClip> clips = new List<UIAnimClip>();
        [SerializeField] private bool useUnscaledTime = true;

        [Serializable]
        public class ClipEvent : UnityEvent<string> { }

        /// <summary>Called with the clip name when a clip finishes playing (not when stopped).</summary>
        public ClipEvent onFinished = new ClipEvent();

        private class Player
        {
            public UIAnimClip clip;
            public float time;
            public float speed;
            public int direction;
            public int loopsLeft; // 0 = infinite
            public UIAnimPlayMode mode;
        }

        private readonly List<Player> playing = new List<Player>();
        private readonly Dictionary<Graphic, Material> materialInstances = new Dictionary<Graphic, Material>();
        private readonly Dictionary<Transform, Color> contentColors = new Dictionary<Transform, Color>();

        public IReadOnlyList<UIAnimClip> Clips => clips;

        public UIAnimClip Find(string clipName)
        {
            for (int i = 0; i < clips.Count; i++)
                if (clips[i].name == clipName) return clips[i];
            return null;
        }

        public bool Has(string clipName) => Find(clipName) != null;

        public float GetDuration(string clipName) => Find(clipName)?.duration ?? 0f;

        public bool IsPlaying(string clipName)
        {
            for (int i = 0; i < playing.Count; i++)
                if (playing[i].clip.name == clipName) return true;
            return false;
        }

        public bool IsAnyPlaying => playing.Count > 0;

        /// <summary>
        /// Plays a clip (restarts it when already playing). Clips that animate the same properties are stopped.
        /// loops: 1 = once, 0 = forever.
        /// </summary>
        public void Play(string clipName, float startAtTime = 0f, int loops = 1, UIAnimPlayMode mode = UIAnimPlayMode.Forward, float speed = 1f)
        {
            var clip = Find(clipName);
            if (clip == null)
            {
                Debug.LogWarning($"[UIAnimations] '{name}' has no clip '{clipName}'.", this);
                return;
            }

            for (int i = playing.Count - 1; i >= 0; i--)
                if (playing[i].clip == clip || Overlaps(playing[i].clip, clip))
                    playing.RemoveAt(i);

            var p = new Player
            {
                clip = clip,
                speed = Mathf.Max(0.0001f, speed),
                loopsLeft = Mathf.Max(0, loops),
                mode = mode,
                direction = mode == UIAnimPlayMode.Reverse ? -1 : 1,
            };
            p.time = mode == UIAnimPlayMode.Reverse ? clip.duration - startAtTime : startAtTime;
            p.time = Mathf.Clamp(p.time, 0f, clip.duration);
            playing.Add(p);
            Apply(clip, p.time);
            if (!enabled) enabled = true;
        }

        public void PlayReverse(string clipName) => Play(clipName, 0f, 1, UIAnimPlayMode.Reverse);

        public void Stop(string clipName)
        {
            for (int i = playing.Count - 1; i >= 0; i--)
                if (playing[i].clip.name == clipName) playing.RemoveAt(i);
        }

        public void StopAll() => playing.Clear();

        /// <summary>Applies a clip at a given time without playing it.</summary>
        public void Evaluate(string clipName, float time)
        {
            var clip = Find(clipName);
            if (clip != null) Apply(clip, Mathf.Clamp(time, 0f, clip.duration));
        }

        /// <summary>Jumps to the end state of a clip.</summary>
        public void SetToEnd(string clipName)
        {
            Stop(clipName);
            Evaluate(clipName, float.MaxValue);
        }

        private static bool Overlaps(UIAnimClip a, UIAnimClip b)
        {
            foreach (var ta in a.tracks)
            foreach (var tb in b.tracks)
                if (ta.Touches(tb)) return true;
            return false;
        }

        private void Update()
        {
            if (playing.Count == 0) return;
            float dt = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
            for (int i = playing.Count - 1; i >= 0; i--)
            {
                if (i >= playing.Count) continue;
                var p = playing[i];
                p.time += dt * p.speed * p.direction;
                bool done = false;
                if (p.direction > 0 && p.time >= p.clip.duration)
                {
                    done = NextLoop(p, p.clip.duration);
                }
                else if (p.direction < 0 && p.time <= 0f)
                {
                    done = NextLoop(p, 0f);
                }

                Apply(p.clip, Mathf.Clamp(p.time, 0f, p.clip.duration));
                if (done)
                {
                    playing.Remove(p);
                    onFinished.Invoke(p.clip.name);
                }
            }
        }

        // Returns true when the clip is finished.
        private static bool NextLoop(Player p, float edge)
        {
            if (p.loopsLeft == 1)
            {
                p.time = edge;
                return true;
            }
            if (p.loopsLeft > 1) p.loopsLeft--;
            if (p.mode == UIAnimPlayMode.PingPong)
            {
                p.direction = -p.direction;
                p.time = edge;
            }
            else
            {
                p.time = p.direction > 0 ? p.time - p.clip.duration : p.time + p.clip.duration;
            }
            return false;
        }

        private void Apply(UIAnimClip clip, float t)
        {
            for (int i = 0; i < clip.tracks.Count; i++) ApplyTrack(clip.tracks[i], t);
        }

        private static bool Has(AnimationCurve c) => c != null && c.length > 0;

        private void ApplyTrack(UIAnimTrack tr, float t)
        {
            if (tr.target == null) return;
            switch (tr.property)
            {
                case UIAnimProperty.RenderOpacity:
                    if (Has(tr.x)) UIWidget.Of(tr.target).RenderOpacity = tr.x.Evaluate(t);
                    break;
                case UIAnimProperty.Color:
                    if (tr.target.TryGetComponent(out Graphic g))
                    {
                        var c = g.color;
                        if (Has(tr.x)) c.r = tr.x.Evaluate(t);
                        if (Has(tr.y)) c.g = tr.y.Evaluate(t);
                        if (Has(tr.z)) c.b = tr.z.Evaluate(t);
                        if (Has(tr.w)) c.a = tr.w.Evaluate(t);
                        g.color = c;
                    }
                    break;
                case UIAnimProperty.Scale:
                {
                    var s = tr.target.localScale;
                    if (Has(tr.x)) s.x = tr.x.Evaluate(t);
                    if (Has(tr.y)) s.y = tr.y.Evaluate(t);
                    tr.target.localScale = s;
                    break;
                }
                case UIAnimProperty.Angle:
                    if (Has(tr.x)) tr.target.localEulerAngles = new Vector3(0f, 0f, -tr.x.Evaluate(t));
                    break;
                case UIAnimProperty.AnchoredPosition:
                    if (tr.target is RectTransform rt)
                    {
                        var p = rt.anchoredPosition;
                        if (Has(tr.x)) p.x = tr.x.Evaluate(t);
                        if (Has(tr.y)) p.y = tr.y.Evaluate(t);
                        rt.anchoredPosition = p;
                    }
                    break;
                case UIAnimProperty.SizeDelta:
                    if (tr.target is RectTransform rs)
                    {
                        var s = rs.sizeDelta;
                        if (Has(tr.x)) s.x = tr.x.Evaluate(t);
                        if (Has(tr.y)) s.y = tr.y.Evaluate(t);
                        rs.sizeDelta = s;
                    }
                    break;
                case UIAnimProperty.SlotPadding:
                    if (tr.target.TryGetComponent(out UISlot slot))
                    {
                        var m = slot.Padding;
                        if (Has(tr.x)) m.left = tr.x.Evaluate(t);
                        if (Has(tr.y)) m.top = tr.y.Evaluate(t);
                        if (Has(tr.z)) m.right = tr.z.Evaluate(t);
                        if (Has(tr.w)) m.bottom = tr.w.Evaluate(t);
                        slot.Padding = m;
                    }
                    break;
                case UIAnimProperty.ProgressPercent:
                    if (Has(tr.x) && tr.target.TryGetComponent(out UIProgressBar bar)) bar.Percent = tr.x.Evaluate(t);
                    break;
                case UIAnimProperty.MaterialFloat:
                    // A material without the parameter (e.g. the default UI material) is left shared: no copy, no effect.
                    if (Has(tr.x) && tr.target.TryGetComponent(out Graphic mg) && mg.material.HasProperty(tr.parameter))
                    {
                        var mat = InstanceMaterial(mg);
                        if (mat != null) mat.SetFloat(tr.parameter, tr.x.Evaluate(t));
                    }
                    break;
                case UIAnimProperty.Visibility:
                    if (Has(tr.x)) UIWidget.Of(tr.target).Visibility = (UIVisibility)Mathf.Clamp(Mathf.RoundToInt(tr.x.Evaluate(t)), 0, 4);
                    break;
                case UIAnimProperty.ContentColor:
                {
                    if (!contentColors.TryGetValue(tr.target, out var cc)) cc = Color.white;
                    if (Has(tr.x)) cc.r = tr.x.Evaluate(t);
                    if (Has(tr.y)) cc.g = tr.y.Evaluate(t);
                    if (Has(tr.z)) cc.b = tr.z.Evaluate(t);
                    if (Has(tr.w)) cc.a = tr.w.Evaluate(t);
                    contentColors[tr.target] = cc;
                    SetContentColor(tr.target, cc);
                    break;
                }
            }
        }

        /// <summary>Multiplies the color of every graphic under target (not target's own) without touching Graphic.color.</summary>
        public static void SetContentColor(Transform target, Color tint)
        {
            var graphics = target.GetComponentsInChildren<Graphic>(true);
            for (int i = 0; i < graphics.Length; i++)
                if (graphics[i].transform != target) graphics[i].canvasRenderer.SetColor(tint);
        }

        private Material InstanceMaterial(Graphic g)
        {
            if (materialInstances.TryGetValue(g, out var m) && m != null && g.material == m) return m;
            m = UIMaterialUtil.GetInstance(g);
            materialInstances[g] = m;
            return m;
        }
    }

    /// <summary>Gives a Graphic its own copy of its material so parameters can change per object.</summary>
    public static class UIMaterialUtil
    {
        private static readonly HashSet<Material> Instances = new HashSet<Material>();

        public static Material GetInstance(Graphic g)
        {
            if (g == null) return null;
            var current = g.material;
            if (current == null || current == g.defaultMaterial) return null;
            if (Instances.Contains(current)) return current;
            if (!Application.isPlaying) return current;
            var inst = new Material(current) { name = current.name + " (Instance)" };
            Instances.Add(inst);
            g.material = inst;
            // The copy is destroyed with the Graphic's GameObject (pages are instantiated and destroyed on every open).
            if (!g.TryGetComponent(out UIMaterialInstanceOwner owner)) owner = g.gameObject.AddComponent<UIMaterialInstanceOwner>();
            owner.Track(inst);
            return inst;
        }

        internal static void Release(Material instance)
        {
            Instances.Remove(instance);
            if (instance != null) UnityEngine.Object.Destroy(instance);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics() => Instances.Clear();

        public static void SetFloat(Graphic g, string property, float value)
        {
            var m = GetInstance(g);
            if (m != null) m.SetFloat(property, value);
        }

        public static void SetTexture(Graphic g, string property, Texture value)
        {
            var m = GetInstance(g);
            if (m != null) m.SetTexture(property, value);
        }
    }
}
