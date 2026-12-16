using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class GizmoPlaneSlider3DSettings
    {
        [SerializeField]
        private float _areaHoverEps;
        [SerializeField]
        private float _extrudeHoverEps;
        [SerializeField]
        private float _borderLineHoverEps;
        [SerializeField]
        private float _borderBoxHoverEps;
        [SerializeField]
        private float _borderTorusHoverEps;
        [SerializeField]
        private bool _isCircleHoverCullEnabled;
        [SerializeField]
        private float _offsetSnapStepRight;
        [SerializeField]
        private float _offsetSnapStepUp;
        [SerializeField]
        private float _rotationSnapStep;
        [SerializeField]
        private GizmoSnapMode _rotationSnapMode;
        [SerializeField]
        private GizmoDblAxisScaleMode _scaleMode;
        [SerializeField]
        private float _scaleSnapStepRight;
        [SerializeField]
        private float _scaleSnapStepUp;
        [SerializeField]
        private float _proportionalScaleSnapStep;
        [SerializeField]
        private float _offsetSensitivity;
        [SerializeField]
        private float _rotationSensitivity;
        [SerializeField]
        private float _scaleSensitivity;

        public float AreaHoverEps { get => default; set { } }
        public float ExtrudeHoverEps { get => default; set { } }
        public float BorderLineHoverEps { get => default; set { } }
        public float BorderBoxHoverEps { get => default; set { } }
        public float BorderTorusHoverEps { get => default; set { } }

        public bool IsCircleHoverCullEnabled
        {
            get
            {
                return _isCircleHoverCullEnabled;
            }
            set
            {
                _isCircleHoverCullEnabled = value;
            }
        }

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

        public GizmoPlaneSlider3DSettings() { }
    }
}
