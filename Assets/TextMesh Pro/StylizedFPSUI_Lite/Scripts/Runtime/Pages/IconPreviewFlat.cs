using UnityEngine;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>Preview screen of the flat icons included in the Lite version. CLOSE (or Back) closes it.</summary>
    public class IconPreviewFlat : UIPage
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
