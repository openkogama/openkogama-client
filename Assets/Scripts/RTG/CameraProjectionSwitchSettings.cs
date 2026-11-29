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
        private float _transitionDurationInSeconds;

        public CameraProjectionSwitchMode SwitchMode { get => default; set { } }
        public float TransitionDurationInSeconds { get => default; set { } }

        public CameraProjectionSwitchSettings() { }
    }
}
