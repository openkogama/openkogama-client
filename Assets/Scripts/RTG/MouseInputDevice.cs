using System;
using UnityEngine;

namespace RTG
{
    public class MouseInputDevice : InputDeviceBase
    {
        private Vector3 _frameDelta;
        private Vector3 _mousePosInLastFrame;

        public override InputDeviceType DeviceType => InputDeviceType.Mouse;

        public MouseInputDevice() { }

        public override Vector3 GetFrameDelta() { return default; }
        public override Ray GetRay(Camera camera) { return default; }
        public override Vector3 GetPositionYAxisUp() { return default; }
        public override bool HasPointer() { return default; }
        public override bool IsButtonPressed(int buttonIndex) { return default; }
        public override bool WasButtonPressedInCurrentFrame(int buttonIndex) { return default; }
        public override bool WasButtonReleasedInCurrentFrame(int buttonIndex) { return default; }
        public override bool WasMoved() { return default; }
        protected override void UpateFrameDeltas() { }
    }
}
