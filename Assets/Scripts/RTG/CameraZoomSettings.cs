using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class CameraZoomSettings : Settings
    {
        [SerializeField]
        private CameraZoomMode _zoomMode;
        [SerializeField]
        private float _orthoStandardZoomSensitivity;
        [SerializeField]
        private float _perspStandardZoomSensitivity;
        [SerializeField]
        private float _orthoSmoothZoomSensitivity;
        [SerializeField]
        private float _perspSmoothZoomSensitivity;
        [SerializeField]
        private float _orthoZoomSmoothValue;
        [SerializeField]
        private float _perspZoomSmoothValue;
        [SerializeField]
        private bool _invertZoomAxis;
        [SerializeField]
        private bool _isZoomEnabled;

        public CameraZoomMode ZoomMode
        {
            get
            {
                return _zoomMode;
            }
            set
            {
                _zoomMode = value;
            }
        }

        public float OrthoStandardZoomSensitivity { get => default; set { } }
        public float PerspStandardZoomSensitivity { get => default; set { } }
        public float OrthoSmoothZoomSensitivity { get => default; set { } }
        public float PerspSmoothZoomSensitivity { get => default; set { } }
        public float OrthoZoomSmoothValue { get => default; set { } }
        public float PerspZoomSmoothValue { get => default; set { } }

        public bool InvertZoomAxis
        {
            get
            {
                return _invertZoomAxis;
            }
            set
            {
                _invertZoomAxis = value;
            }
        }

        public bool IsZoomEnabled
        {
            get
            {
                return _isZoomEnabled;
            }
            set
            {
                _isZoomEnabled = value;
            }
        }

        public CameraZoomSettings() { }

        public float GetZoomSmoothValue(Camera camera) { return default; }
        public float GetZoomSensitivity(Camera camera) { return default; }
    }
}
