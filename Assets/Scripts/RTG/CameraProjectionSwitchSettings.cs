using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class CameraProjectionSwitchSettings : Settings
    {
        [SerializeField]
        private CameraProjectionSwitchMode _switchMode;
        [SerializeField]
        private float _transitionDurationInSeconds = 0.23f;

        public CameraProjectionSwitchMode SwitchMode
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

        public float TransitionDurationInSeconds { get => default; set { } }

        public CameraProjectionSwitchSettings() { }
    }
}
