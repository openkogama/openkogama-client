using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class CameraPanSettings : Settings
    {
        [SerializeField]
        private CameraPanMode _panMode;
        [SerializeField]
        private float _standardPanSensitivity;
        [SerializeField]
        private float _smoothPanSensitivity;
        [SerializeField]
        private float _smoothValue;
        [SerializeField]
        private bool _invertX;
        [SerializeField]
        private bool _invertY;
        [SerializeField]
        private bool _isPanningEnabled;

        public CameraPanMode PanMode { get => default; set { } }
        public float StandardPanSensitivity { get => default; set { } }
        public float SmoothPanSensitivity { get => default; set { } }
        public float Sensitivity { get => default; }
        public float SmoothValue { get => default; set { } }
        public bool InvertX { get => default; set { } }
        public bool InvertY { get => default; set { } }
        public bool IsPanningEnabled { get => default; set { } }

        public CameraPanSettings() { }
    }
}
