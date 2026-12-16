using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class GizmoLineSlider2DSettings
    {
        [SerializeField]
        private float _lineHoverEps = 10f;
        [SerializeField]
        private float _boxHoverEps = 10f;
        [SerializeField]
        private float _offsetSnapStep = 1f;
        [SerializeField]
        private float _rotationSnapStep = 15f;
        [SerializeField]
        private GizmoSnapMode _rotationSnapMode;
        [SerializeField]
        private float _scaleSnapStep = 0.1f;
        [SerializeField]
        private float _offsetSensitivity = 1f;
        [SerializeField]
        private float _rotationSensitivity = 0.45f;
        [SerializeField]
        private float _scaleSensitivity = 1f;

        public float LineHoverEps { get => default; set { } }
        public float BoxHoverEps { get => default; set { } }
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

        public GizmoLineSlider2DSettings() { }
    }
}
