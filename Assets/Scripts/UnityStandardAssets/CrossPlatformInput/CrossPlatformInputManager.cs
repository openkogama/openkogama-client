using System;
using UnityEngine;

namespace UnityStandardAssets.CrossPlatformInput
{
    public static class CrossPlatformInputManager
    {
        private static VirtualInput activeInput;
        private static readonly VirtualInput s_TouchInput;
        private static readonly VirtualInput s_HardwareInput;

        public static Vector3 mousePosition { get => default; }

        public enum ActiveInputMethod
        {
            Hardware = 0,
            Touch = 1
        }

        public class VirtualAxis
        {
            private float m_Value;

            public string name { get; private set; }
            public bool matchWithInputManager { get; private set; }
            public float GetValue { get => default; }
            public float GetValueRaw { get => default; }

            public VirtualAxis(string name) { }
            public VirtualAxis(string name, bool matchToInputSettings) { }

            public void Remove() { }
            public void Update(float value) { }
        }

        public class VirtualButton
        {
            private int m_LastPressedFrame;
            private int m_ReleasedFrame;
            private bool m_Pressed;

            public string name { get; private set; }
            public bool matchWithInputManager { get; private set; }
            public bool GetButton { get => default; }
            public bool GetButtonDown { get => default; }
            public bool GetButtonUp { get => default; }

            public VirtualButton(string name) { }
            public VirtualButton(string name, bool matchToInputSettings) { }

            public void Pressed() { }
            public void Released() { }
            public void Remove() { }
        }

        static CrossPlatformInputManager() { }

        public static void SwitchActiveInputMethod(ActiveInputMethod activeInputMethod) { }
        public static bool AxisExists(string name) { return default; }
        public static bool ButtonExists(string name) { return default; }
        public static void RegisterVirtualAxis(VirtualAxis axis) { }
        public static void RegisterVirtualButton(VirtualButton button) { }
        public static void UnRegisterVirtualAxis(string name) { }
        public static void UnRegisterVirtualButton(string name) { }
        public static VirtualAxis VirtualAxisReference(string name) { return default; }
        public static float GetAxis(string name) { return default; }
        public static float GetAxisRaw(string name) { return default; }
        private static float GetAxis(string name, bool raw) { return default; }
        public static bool GetButton(string name) { return default; }
        public static bool GetButtonDown(string name) { return default; }
        public static bool GetButtonUp(string name) { return default; }
        public static void SetButtonDown(string name) { }
        public static void SetButtonUp(string name) { }
        public static void SetAxisPositive(string name) { }
        public static void SetAxisNegative(string name) { }
        public static void SetAxisZero(string name) { }
        public static void SetAxis(string name, float value) { }
        public static void SetVirtualMousePositionX(float f) { }
        public static void SetVirtualMousePositionY(float f) { }
        public static void SetVirtualMousePositionZ(float f) { }
    }
}
