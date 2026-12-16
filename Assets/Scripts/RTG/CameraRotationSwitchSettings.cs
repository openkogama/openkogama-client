using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class CameraRotationSwitchSettings : Settings
    {
        private static readonly float _minConstantDuration = 0.1f;
        [SerializeField]
        private CameraRotationSwitchMode _switchMode = CameraRotationSwitchMode.Smooth;
        [SerializeField]
        private CameraRotationSwitchType _switchType;
        [SerializeField]
        private float _constantSwitchDurationInSeconds = 0.3f;
        [SerializeField]
        private float _smoothValue = 8f;

        public CameraRotationSwitchMode SwitchMode
        {
            get
            {
                return _switchMode;
            }
            set
            {
                _switchMode = value;
            }
        }

        public CameraRotationSwitchType SwitchType
        {
            get
            {
                return _switchType;
            }
            set
            {
                _switchType = value;
            }
        }

        public float ConstantSwitchDurationInSeconds { get => default; set { } }
        public float SmoothValue { get => default; set { } }

        public CameraRotationSwitchSettings() { }
        static CameraRotationSwitchSettings() { }
    }
}
