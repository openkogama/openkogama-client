using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class CameraLookAroundSettings : Settings
    {
        [SerializeField]
        private CameraLookAroundMode _lookAroundMode;
        [SerializeField]
        private float _standardLookAroundSensitivity;
        [SerializeField]
        private float _smoothLookAroundSensitivity;
        [SerializeField]
        private float smoothValue;
        [SerializeField]
        private bool _invertX;
        [SerializeField]
        private bool _invertY;
        [SerializeField]
        private bool _isLookAroundEnabled;

        public CameraLookAroundMode LookAroundMode { get => default; set { } }
        public float StandardLookAroundSensitivity { get => default; set { } }
        public float SmoothLookAroundSensitivity { get => default; set { } }
        public float Sensitivity { get => default; }
        public float SmoothValue { get => default; set { } }
        public bool InvertX { get => default; set { } }
        public bool InvertY { get => default; set { } }
        public bool IsLookAroundEnabled { get => default; set { } }

        public CameraLookAroundSettings() { }
    }
}
