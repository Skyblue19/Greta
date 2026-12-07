using System;
using UnityEngine;
#if GRETA_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
#endif

// Keyboard and mouse input for the GretaUnity scripts, working with both input systems:
// - the Input System package, when the project has it and has enabled it (Player Settings > Active Input Handling);
// - the legacy Input Manager otherwise.
// GRETA_INPUT_SYSTEM is defined by GretaUnity.asmdef when com.unity.inputsystem is installed.
// Values follow the legacy conventions ("Mouse X/Y" axes, "Mouse ScrollWheel"), so the callers keep their tuning.
public static class GretaInput
{
#if GRETA_INPUT_SYSTEM && ENABLE_INPUT_SYSTEM
    // Legacy Input Manager sensitivity of the "Mouse X", "Mouse Y" and "Mouse ScrollWheel" axes.
    private const float MouseAxisSensitivity = 0.1f;

    public static bool GetKey(KeyCode key) { KeyControl k = Control(key); return k != null && k.isPressed; }
    public static bool GetKeyDown(KeyCode key) { KeyControl k = Control(key); return k != null && k.wasPressedThisFrame; }
    public static bool GetKeyUp(KeyCode key) { KeyControl k = Control(key); return k != null && k.wasReleasedThisFrame; }

    public static bool GetMouseButton(int button)
    {
        Mouse mouse = Mouse.current;
        if (mouse == null) return false;
        switch (button)
        {
            case 0: return mouse.leftButton.isPressed;
            case 1: return mouse.rightButton.isPressed;
            case 2: return mouse.middleButton.isPressed;
            default: return false;
        }
    }

    // Equivalent of Input.GetAxis("Mouse X") / ("Mouse Y").
    public static float MouseX { get { return Mouse.current != null ? Mouse.current.delta.ReadValue().x * MouseAxisSensitivity : 0f; } }
    public static float MouseY { get { return Mouse.current != null ? Mouse.current.delta.ReadValue().y * MouseAxisSensitivity : 0f; } }

    // Equivalent of Input.GetAxis("Mouse ScrollWheel"): about 0.1 per wheel notch.
    public static float MouseScrollWheel
    {
        get
        {
            if (Mouse.current == null) return 0f;
            float notches = Mouse.current.scroll.ReadValue().y;
            if (Mathf.Abs(notches) >= 10f) notches /= 120f; // raw Windows wheel units (120 per notch)
            return notches * MouseAxisSensitivity;
        }
    }

    private static KeyControl Control(KeyCode code)
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || code == KeyCode.None) return null;
        Key key;
        string name = code.ToString();
        if (name.StartsWith("Alpha")) name = "Digit" + name.Substring(5);          // Alpha1 -> Digit1
        else if (name.StartsWith("Keypad") && name.Length == 7) name = "Numpad" + name.Substring(6); // Keypad1 -> Numpad1
        else if (name == "Return") name = "Enter";
        if (!Enum.TryParse(name, out key) || key == Key.None) return null;
        return keyboard[key];
    }
#else
    public static bool GetKey(KeyCode key) { return Input.GetKey(key); }
    public static bool GetKeyDown(KeyCode key) { return Input.GetKeyDown(key); }
    public static bool GetKeyUp(KeyCode key) { return Input.GetKeyUp(key); }
    public static bool GetMouseButton(int button) { return Input.GetMouseButton(button); }
    public static float MouseX { get { return Input.GetAxis("Mouse X"); } }
    public static float MouseY { get { return Input.GetAxis("Mouse Y"); } }
    public static float MouseScrollWheel { get { return Input.GetAxis("Mouse ScrollWheel"); } }
#endif
}
