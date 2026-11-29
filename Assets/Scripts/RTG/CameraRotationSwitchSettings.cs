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

        public CameraRotationSwitchMode SwitchMode { get => default; set { } }
        public CameraRotationSwitchType SwitchType { get => default; set { } }
        public float ConstantSwitchDurationInSeconds { get => default; set { } }
        public float SmoothValue { get => default; set { } }

        public CameraRotationSwitchSettings() { }
        static CameraRotationSwitchSettings() { }
    }
}
