using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace MysteryIsland
{
    /// <summary>Input wrapper that works with the new Input System, the legacy Input Manager, or both.</summary>
    public static class GameInput
    {
        public static float LookSensitivity = 1f;

        public static Vector2 Move
        {
            get
            {
                float x = 0f, y = 0f;
    #if ENABLE_INPUT_SYSTEM
                Keyboard k = Keyboard.current;
                if (k != null)
                {
                    if (k.dKey.isPressed || k.rightArrowKey.isPressed) x += 1f;
                    if (k.aKey.isPressed || k.leftArrowKey.isPressed) x -= 1f;
                    if (k.wKey.isPressed || k.upArrowKey.isPressed) y += 1f;
                    if (k.sKey.isPressed || k.downArrowKey.isPressed) y -= 1f;
                }
                Gamepad g = Gamepad.current;
                if (g != null)
                {
                    Vector2 s = g.leftStick.ReadValue();
                    if (s.sqrMagnitude > 0.04f) { x += s.x; y += s.y; }
                }
    #else
                x = Input.GetAxisRaw("Horizontal");
                y = Input.GetAxisRaw("Vertical");
    #endif
                Vector2 v = new Vector2(x, y);
                return v.sqrMagnitude > 1f ? v.normalized : v;
            }
        }

        /// <summary>Camera look delta in degrees for this frame.</summary>
        public static Vector2 Look
        {
            get
            {
    #if ENABLE_INPUT_SYSTEM
                Vector2 d = Vector2.zero;
                Mouse m = Mouse.current;
                if (m != null) d += m.delta.ReadValue() * 0.09f;
                Gamepad g = Gamepad.current;
                if (g != null) d += g.rightStick.ReadValue() * 140f * Time.unscaledDeltaTime;
                return d * LookSensitivity;
    #else
                return new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 2.2f * LookSensitivity;
    #endif
            }
        }

        public static float Zoom
        {
            get
            {
    #if ENABLE_INPUT_SYSTEM
                Mouse m = Mouse.current;
                return m != null ? m.scroll.ReadValue().y / 120f : 0f;
    #else
                return Input.GetAxis("Mouse ScrollWheel") * 10f;
    #endif
            }
        }

        public static bool JumpDown
        {
            get
            {
    #if ENABLE_INPUT_SYSTEM
                Keyboard k = Keyboard.current; Gamepad g = Gamepad.current;
                return (k != null && k.spaceKey.wasPressedThisFrame) || (g != null && g.buttonSouth.wasPressedThisFrame);
    #else
                return Input.GetKeyDown(KeyCode.Space);
    #endif
            }
        }

        public static bool JumpHeld
        {
            get
            {
    #if ENABLE_INPUT_SYSTEM
                Keyboard k = Keyboard.current; Gamepad g = Gamepad.current;
                return (k != null && k.spaceKey.isPressed) || (g != null && g.buttonSouth.isPressed);
    #else
                return Input.GetKey(KeyCode.Space);
    #endif
            }
        }

        public static bool Sprint
        {
            get
            {
    #if ENABLE_INPUT_SYSTEM
                Keyboard k = Keyboard.current; Gamepad g = Gamepad.current;
                return (k != null && k.leftShiftKey.isPressed) || (g != null && g.rightShoulder.isPressed);
    #else
                return Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
    #endif
            }
        }

        public static bool InteractDown
        {
            get
            {
    #if ENABLE_INPUT_SYSTEM
                Keyboard k = Keyboard.current; Gamepad g = Gamepad.current;
                return (k != null && k.eKey.wasPressedThisFrame) || (g != null && g.buttonWest.wasPressedThisFrame);
    #else
                return Input.GetKeyDown(KeyCode.E);
    #endif
            }
        }

        /// <summary>Advance dialogue: E, Enter, Space or left click.</summary>
        public static bool ConfirmDown
        {
            get
            {
    #if ENABLE_INPUT_SYSTEM
                Keyboard k = Keyboard.current; Gamepad g = Gamepad.current; Mouse m = Mouse.current;
                return (k != null && (k.eKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame || k.spaceKey.wasPressedThisFrame))
                    || (g != null && (g.buttonSouth.wasPressedThisFrame || g.buttonWest.wasPressedThisFrame))
                    || (m != null && m.leftButton.wasPressedThisFrame);
    #else
                return Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0);
    #endif
            }
        }

        public static bool PauseDown
        {
            get
            {
    #if ENABLE_INPUT_SYSTEM
                Keyboard k = Keyboard.current; Gamepad g = Gamepad.current;
                return (k != null && (k.escapeKey.wasPressedThisFrame || k.pKey.wasPressedThisFrame)) || (g != null && g.startButton.wasPressedThisFrame);
    #else
                return Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P);
    #endif
            }
        }

        public static void LockCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}
