using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class CameraRotationSwitchSettings : Settings
    {
        private static readonly float _minConstantDuration;
        [SerializeField]
        private CameraRotationSwitchMode _switchMode;
        [SerializeField]
        private CameraRotationSwitchType _switchType;
        [SerializeField]
        private float _constantSwitchDurationInSeconds;
        [SerializeField]
        private float _smoothValue;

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
