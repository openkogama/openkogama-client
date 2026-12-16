using System;

namespace RTG
{
    public class RTInputDevice : MonoSingleton<RTG.RTInputDevice>
    {
        private IInputDevice _inputDevice;

        public IInputDevice Device => _inputDevice;
        public InputDeviceType DeviceType => _inputDevice.DeviceType;

        public RTInputDevice() { }

        public void Update_SystemCall()
        {
            _inputDevice.Update();
        }

        private void Awake()
        {
            _inputDevice = new MouseInputDevice();
        }
    }
}
