using System;
using UnityEngine;

namespace RTG
{
    public static class RTInput
    {
        public static Vector3 MousePosition { get => default; }
        public static bool IsMousePresent { get => default; }
        public static int TouchCount { get => default; }

        public static bool WasLeftMouseButtonPressedThisFrame() { return default; }
        public static bool WasRightMouseButtonPressedThisFrame() { return default; }
        public static bool WasMiddleMouseButtonPressedThisFrame() { return default; }
        public static bool WasMouseButtonPressedThisFrame(int mouseButton) { return default; }
        public static bool WasMouseButtonReleasedThisFrame(int mouseButton) { return default; }
        public static bool IsLeftMouseButtonPressed() { return default; }
        public static bool IsRightMouseButtonPressed() { return default; }
        public static bool IsMiddleMouseButtonPressed() { return default; }
        public static bool IsMouseButtonPressed(int mouseButton) { return default; }
        public static bool WasMouseMoved() { return default; }
        public static float MouseAxisX() { return default; }
        public static float MouseAxisY() { return default; }
        public static float MouseScroll() { return default; }
        public static bool WasKeyPressedThisFrame(KeyCode keyCode) { return default; }
        public static bool IsKeyPressed(KeyCode keyCode) { return default; }
        public static Vector2 TouchDelta(int touchIndex) { return default; }
        public static Vector2 TouchPosition(int touchIndex) { return default; }
        public static bool TouchBegan(int touchIndex) { return default; }
        public static bool TouchEndedOrCanceled(int touchIndex) { return default; }
        public static bool TouchMoved(int touchIndex) { return default; }
    }
}
