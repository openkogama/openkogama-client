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
        private float _standardOrbitSensitivity;
        [SerializeField]
        private float _smoothOrbitSensitivity;
        [SerializeField]
        private float _smoothValue;
        [SerializeField]
        private bool _invertX;
        [SerializeField]
        private bool _invertY;
        [SerializeField]
        private bool _isOrbitEnabled;

        public CameraOrbitMode OrbitMode { get => default; set { } }
        public float StandardOrbitSensitivity { get => default; set { } }
        public float SmoothOrbitSensitivity { get => default; set { } }
        public float OrbitSensitivity { get => default; }
        public float SmoothValue { get => default; set { } }
        public bool InvertX { get => default; set { } }
        public bool InvertY { get => default; set { } }
        public bool IsOrbitEnabled { get => default; set { } }

        public CameraOrbitSettings() { }
    }
}
