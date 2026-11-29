using System;
using UnityEngine;
using UnityStandardAssets.CrossPlatformInput;

namespace UnityStandardAssets.CrossPlatformInput.PlatformSpecific
{
    public class TouchInput : VirtualInput
    {
        public TouchInput() { }

        private void AddButton(string name) { }
        private void AddAxes(string name) { }
        public override float GetAxis(string name, bool raw) { return default; }
        public override void SetButtonDown(string name) { }
        public override void SetButtonUp(string name) { }
        public override void SetAxisPositive(string name) { }
        public override void SetAxisNegative(string name) { }
        public override void SetAxisZero(string name) { }
        public override void SetAxis(string name, float value) { }
        public override bool GetButtonDown(string name) { return default; }
        public override bool GetButtonUp(string name) { return default; }
        public override bool GetButton(string name) { return default; }
        public override Vector3 MousePosition() { return default; }
    }
}
