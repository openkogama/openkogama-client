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
        private float _standardPanSensitivity = 1f;
        [SerializeField]
        private float _smoothPanSensitivity = 0.7f;
        [SerializeField]
        private float _smoothValue = 4f;
        [SerializeField]
        private bool _invertX;
        [SerializeField]
        private bool _invertY;
        [SerializeField]
        private bool _isPanningEnabled = true;

        public CameraPanMode PanMode
        {
            get
            {
                return _panMode;
            }
            set
            {
                _panMode = value;
            }
        }

        public float StandardPanSensitivity { get => default; set { } }
        public float SmoothPanSensitivity { get => default; set { } }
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

        public bool IsPanningEnabled
        {
            get
            {
                return _isPanningEnabled;
            }
            set
            {
                _isPanningEnabled = value;
            }
        }

        public CameraPanSettings() { }
    }
}
