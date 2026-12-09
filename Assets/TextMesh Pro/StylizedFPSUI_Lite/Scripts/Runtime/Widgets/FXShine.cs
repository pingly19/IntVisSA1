using UnityEngine;
using UnityEngine.UI;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>One-shot light sweep over a mask texture, driven through the Shine material.</summary>
    public class FXShine : UIUserWidget
    {
        [Tooltip("Shape of the sweep (alpha); usually the texture of the button it covers.")]
        [SerializeField] private Texture2D maskTexture;
        [SerializeField, Min(0f)] private float duration = 0.55f;
        [SerializeField] private float intensity = 0.85f;

        [Header("Parts")]
        [SerializeField] private Image imgShine;

        private float shineTime;
        private bool shinePlaying;
        private int lastStepFrame = -1;

        public override void PreConstruct() => ApplyParams();

        /// <summary>Resets the sweep and applies Intensity and Mask Texture to the material.</summary>
        public void ApplyParams()
        {
            // Material parameters are only written to the runtime instance, never to the shared material asset.
            if (imgShine == null || !Application.isPlaying) return;
            UIMaterialUtil.SetFloat(imgShine, "_Progress", 0f);
            UIMaterialUtil.SetFloat(imgShine, "_Intensity", intensity);
            if (maskTexture != null) UIMaterialUtil.SetTexture(imgShine, "_Mask", maskTexture);
        }

        /// <summary>Starts the sweep (restarts it when already playing).</summary>
        public void Play()
        {
            shineTime = 0f;
            if (shinePlaying) return;
            shinePlaying = true;
            ShineStep();
        }

        private void ShineStep()
        {
            lastStepFrame = Time.frameCount;
            shineTime += Time.unscaledDeltaTime;
            float t = shineTime / duration;
            if (imgShine != null) UIMaterialUtil.SetFloat(imgShine, "_Progress", Mathf.Min(t, 1f));
            if (!(t < 1f)) shinePlaying = false;
        }

        private void Update()
        {
            if (shinePlaying && lastStepFrame != Time.frameCount) ShineStep();
        }
    }
}
