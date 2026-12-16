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
        private float _standardLookAroundSensitivity = 5f;
        [SerializeField]
        private float _smoothLookAroundSensitivity = 5f;
        [SerializeField]
        private float smoothValue = 4f;
        [SerializeField]
        private bool _invertX;
        [SerializeField]
        private bool _invertY;
        [SerializeField]
        private bool _isLookAroundEnabled = true;

        public CameraLookAroundMode LookAroundMode
        {
            get
            {
                return _lookAroundMode;
            }
            set
            {
                _lookAroundMode = value;
            }
        }

        public float StandardLookAroundSensitivity { get => default; set { } }
        public float SmoothLookAroundSensitivity { get => default; set { } }
        public float Sensitivity { get => default; }
        public float SmoothValue { get => default; set { } }

        public bool InvertX
        {
            get
            {
                return _invertX;
            }
            set
            {
                _invertX = value;
            }
        }

        public bool InvertY
        {
            get
            {
                return _invertY;
            }
            set
            {
                _invertY = value;
            }
        }

        public bool IsLookAroundEnabled
        {
            get
            {
                return _isLookAroundEnabled;
            }
            set
            {
                _isLookAroundEnabled = value;
            }
        }

        public CameraLookAroundSettings() { }
    }
}
