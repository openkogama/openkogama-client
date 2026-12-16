using System;
using UnityEngine;

namespace RTG
{
    public class TouchInputDevice : InputDeviceBase
    {
        private int _maxNumberOfTouches;

        public int MaxNumberOfTouches => _maxNumberOfTouches;
        public int TouchCount { get => default; }
        public override InputDeviceType DeviceType => InputDeviceType.Touch;

        public TouchInputDevice(int maxNumberOfTouches) { }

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
