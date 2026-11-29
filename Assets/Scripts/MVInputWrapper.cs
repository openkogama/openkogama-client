using System;
using UnityEngine;

internal static class MVInputWrapper
{
    private static float mouseSensitivtyModifier;
    private static InputSuppression isInputAllSuppressed;
    private static InputSuppression isShortcutKeysSuppressed;
    private static InputSuppression isInGameInputSuppressed;
    private static IKogamaInputMap inputMap;

    public static float MouseSensitivityModifier { get => default; set { } }
    public static bool IsAllInputSuppressed { get => default; }
    public static bool IsShortcutKeysSuppressed { get => default; }
    public static bool IsInGameInputSuppressed { get => default; }

    public class InputSuppression
    {
        private int suppressionFrame;

        protected virtual bool IsSuppressed { get => default; set { } }

        protected InputSuppression(bool a) { }

        public static implicit operator InputSuppression(bool a) { return default; }
        public static implicit operator bool(InputSuppression a) { return default; }
    }

    static MVInputWrapper() { }

    public static void SuppressAllInput() { }
    public static void SuppressShortcutKeys() { }
    public static void SuppressInGameInput() { }
    public static void SetInputMap(IKogamaInputMap inputMap) { }
    public static bool GetBooleanControl(KogamaControls control) { return default; }
    public static bool GetBooleanControlDown(KogamaControls control) { return default; }
    public static bool GetBooleanControlUp(KogamaControls control) { return default; }
    private static bool GetBooleanControl(KogamaControls control, KeyState keyState) { return default; }
    public static Vector3 GetPointerPosition() { return default; }
    public static float GetAxis(string axis) { return default; }
    public static float GetAxisWithoutSensitivity(string axis) { return default; }
    public static float GetAxisRaw(string axis) { return default; }
    public static float GetAxisRawWithoutSensitivity(string axis) { return default; }
    public static void ResetInput() { }
    public static bool GetBooleanControlDeviceDependent(KogamaControls kogamaControls) { return default; }
    public static bool DebugGetKeyDown(KeyCode key) { return default; }
    public static bool DebugGetKeyDown(string st) { return default; }
    public static bool DebugGetKey(KeyCode key) { return default; }
    public static bool DebugGetKey(string st) { return default; }
    public static bool DebugGetKeyUp(KeyCode key) { return default; }
    public static bool DebugGetKeyUp(string st) { return default; }
    public static bool InputCharActive(KeyCode key) { return default; }
    public static bool InputCharActiveDown(KeyCode key) { return default; }
    public static string GetStringInput() { return default; }
}
