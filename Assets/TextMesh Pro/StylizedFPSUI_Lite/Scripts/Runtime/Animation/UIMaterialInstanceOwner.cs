using System.Collections.Generic;
using UnityEngine;

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>
    /// Destroys the material copies <see cref="UIMaterialUtil"/> made for this GameObject's Graphic when the
    /// GameObject is destroyed. Added at runtime; not meant to be added by hand.
    /// </summary>
    [AddComponentMenu("")]
    [DisallowMultipleComponent]
    public class UIMaterialInstanceOwner : MonoBehaviour
    {
        private readonly List<Material> instances = new List<Material>();

        internal void Track(Material instance)
        {
            if (instance != null && !instances.Contains(instance)) instances.Add(instance);
        }

        private void OnDestroy()
        {
            for (int i = 0; i < instances.Count; i++) UIMaterialUtil.Release(instances[i]);
            instances.Clear();
        }
    }
}
