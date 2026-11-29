using System;

namespace RTG
{
    public class RTInputDevice : MonoSingleton<RTG.RTInputDevice>
    {
        private IInputDevice _inputDevice;

        public IInputDevice Device { get => default; }
        public InputDeviceType DeviceType { get => default; }

        public RTInputDevice() { }

        public void Update_SystemCall() { }
        private void Awake() { }
    }
}
