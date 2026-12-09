using UnityEngine;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>Lists what the full version adds. CLOSE (or Back) closes it.</summary>
    public class FullVersionInfo : UIPage
    {
        [Header("Parts")]
        [SerializeField] private BtnPlay btnClose;

        protected override void Awake()
        {
            base.Awake();
            if (btnClose != null) btnClose.onClicked.AddListener(() => UINavigation.UIGoBack(this));
        }
    }
}
