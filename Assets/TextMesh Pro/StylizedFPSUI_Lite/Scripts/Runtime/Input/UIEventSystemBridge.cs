using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>
    /// Makes the EventSystem work with either input backend: InputSystemUIInputModule when the project
    /// uses the Input System, otherwise the StandaloneInputModule.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    [RequireComponent(typeof(EventSystem))]
    [AddComponentMenu("Stylized FPS UI Lite/Input/UI Event System Bridge")]
    public class UIEventSystemBridge : MonoBehaviour
    {
        private void Awake()
        {
#if ENABLE_INPUT_SYSTEM
            var legacy = GetComponent<StandaloneInputModule>();
            if (legacy != null) DestroyImmediate(legacy);
            if (GetComponent<InputSystemUIInputModule>() == null)
                gameObject.AddComponent<InputSystemUIInputModule>();
#else
            if (GetComponent<BaseInputModule>() == null)
                gameObject.AddComponent<StandaloneInputModule>();
#endif
        }
    }
}
