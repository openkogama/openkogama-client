using System;
using UnityEngine;

namespace RTG
{
    public abstract class InputDeviceBase : IInputDevice
    {
        private float _doubleTapDelay = 0.5f;
        private float _lastTapTime;
        private bool _didDoubleTap;
        private int _maxNumDeltaCaptures = 50;
        private InputDeviceDeltaCapture[] _deltaCaptures = new InputDeviceDeltaCapture[50];

        public bool DidDoubleTap => _didDoubleTap;
        public float DoubleTapDelay { get => default; set { } }
        public abstract InputDeviceType DeviceType { get; }

        public event InputDeviceDoubleTapHandler DoubleTap;

        public InputDeviceBase() { }

        public void SetMaxNumDeltaCaptures(int maxNumDeltaCaptures) { }
        public bool CreateDeltaCapture(Vector3 deltaOrigin, out int deltaCaptureId) { deltaCaptureId = default; return default; }
        public void RemoveDeltaCapture(int deltaCaptureId) { }
        public Vector3 GetCaptureDelta(int deltaCaptureId) { return default; }
        public abstract Vector3 GetFrameDelta();
        public abstract Ray GetRay(Camera camera);
        public abstract Vector3 GetPositionYAxisUp();
        public abstract bool HasPointer();
        public abstract bool IsButtonPressed(int buttonIndex);
        public abstract bool WasButtonPressedInCurrentFrame(int buttonIndex);
        public abstract bool WasButtonReleasedInCurrentFrame(int buttonIndex);
        public abstract bool WasMoved();
        public void Update() { }
        protected abstract void UpateFrameDeltas();
        private void UpdateDeltaCaptures() { }
        private void DetectAndHandleDoubleTap() { }
    }
}
