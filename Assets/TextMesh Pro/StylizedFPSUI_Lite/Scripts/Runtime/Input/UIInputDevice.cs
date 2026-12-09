#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#else
using UnityEngine;
#endif

namespace Indigolay.StylizedFPSUI.Lite
{
    /// <summary>
    /// Reads the Back key (Escape) with either the Input System or the legacy Input Manager.
    /// The Lite version is made for mouse and keyboard (gamepad navigation and prompts are in the full version).
    /// </summary>
    public static class UIInputDevice
    {
        /// <summary>True on the frame Escape was pressed.</summary>
        public static bool BackDown
        {
            get
            {
#if ENABLE_INPUT_SYSTEM
                var kb = Keyboard.current;
                return kb != null && kb.escapeKey.wasPressedThisFrame;
#else
                return Input.GetKeyDown(KeyCode.Escape);
#endif
            }
        }
    }
}
