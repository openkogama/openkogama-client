using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class GizmoLineSlider3DSettings
    {
        [SerializeField]
        private float _lineHoverEps;
        [SerializeField]
        private float _boxHoverEps;
        [SerializeField]
        private float _cylinderHoverEps;
        [SerializeField]
        private float _offsetSnapStep;
        [SerializeField]
        private float _rotationSnapStep;
        [SerializeField]
        private GizmoSnapMode _rotationSnapMode;
        [SerializeField]
        private float _scaleSnapStep;
        [SerializeField]
        private float _offsetSensitivity;
        [SerializeField]
        private float _rotationSensitivity;
        [SerializeField]
        private float _scaleSensitivity;

        public float LineHoverEps { get => default; set { } }
        public float BoxHoverEps { get => default; set { } }
        public float CylinderHoverEps { get => default; set { } }
        public float OffsetSnapStep { get => default; set { } }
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

        public float ScaleSnapStep { get => default; set { } }
        public float OffsetSensitivity { get => default; set { } }
        public float RotationSensitivity { get => default; set { } }
        public float ScaleSensitivity { get => default; set { } }

        public GizmoLineSlider3DSettings() { }
    }
}
