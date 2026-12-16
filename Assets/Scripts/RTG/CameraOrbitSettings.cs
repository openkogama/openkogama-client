using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class CameraOrbitSettings : Settings
    {
        [SerializeField]
        private CameraOrbitMode _orbitMode;
        [SerializeField]
        private float _standardOrbitSensitivity = 5f;
        [SerializeField]
        private float _smoothOrbitSensitivity = 5f;
        [SerializeField]
        private float _smoothValue = 8f;
        [SerializeField]
        private bool _invertX;
        [SerializeField]
        private bool _invertY;
        [SerializeField]
        private bool _isOrbitEnabled = true;

        public CameraOrbitMode OrbitMode
        {
            get
            {
                return _orbitMode;
            }
            set
            {
                _orbitMode = value;
            }
        }

        public float StandardOrbitSensitivity { get => default; set { } }
        public float SmoothOrbitSensitivity { get => default; set { } }
        public float OrbitSensitivity { get => default; }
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

        public bool IsOrbitEnabled
        {
            get
            {
                return _isOrbitEnabled;
            }
            set
            {
                _isOrbitEnabled = value;
            }
        }

        public CameraOrbitSettings() { }
    }
}
