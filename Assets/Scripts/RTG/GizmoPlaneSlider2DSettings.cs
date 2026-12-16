using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class GizmoPlaneSlider2DSettings
    {
        [SerializeField]
        private float _areaHoverEps = 0.00001f;
        [SerializeField]
        private float _borderLineHoverEps = 7f;
        [SerializeField]
        private float _thickBorderPolyHoverEps = 7f;
        [SerializeField]
        private float _offsetSnapStepRight = 1f;
        [SerializeField]
        private float _offsetSnapStepUp = 1f;
        [SerializeField]
        private float _rotationSnapStep = 15f;
        [SerializeField]
        private GizmoSnapMode _rotationSnapMode;
        [SerializeField]
        private GizmoDblAxisScaleMode _scaleMode = GizmoDblAxisScaleMode.Proportional;
        [SerializeField]
        private float _scaleSnapStepRight = 0.1f;
        [SerializeField]
        private float _scaleSnapStepUp = 0.1f;
        [SerializeField]
        private float _proportionalScaleSnapStep = 0.1f;
        [SerializeField]
        private float _offsetSensitivity = 1f;
        [SerializeField]
        private float _rotationSensitivity = 0.45f;
        [SerializeField]
        private float _scaleSensitivity = 1f;

        public float AreaHoverEps { get => default; set { } }
        public float BorderLineHoverEps { get => default; set { } }
        public float ThickBorderPolyHoverEps { get => default; set { } }
        public float OffsetSnapStepRight { get => default; set { } }
        public float OffsetSnapStepUp { get => default; set { } }
        public float RotationSnapStep { get => default; set { } }

        public GizmoSnapMode RotationSnapMode
        {
            get
            {
                return _rotationSnapMode;
            }
            set
            {
                _rotationSnapMode = value;
            }
        }

        public GizmoDblAxisScaleMode ScaleMode
        {
            get
            {
                return _scaleMode;
            }
            set
            {
                _scaleMode = value;
            }
        }

        public float ScaleSnapStepRight { get => default; set { } }
        public float ScaleSnapStepUp { get => default; set { } }
        public float ProportionalScaleSnapStep { get => default; set { } }
        public float OffsetSensitivity { get => default; set { } }
        public float RotationSensitivity { get => default; set { } }
        public float ScaleSensitivity { get => default; set { } }

        public GizmoPlaneSlider2DSettings() { }
    }
}
