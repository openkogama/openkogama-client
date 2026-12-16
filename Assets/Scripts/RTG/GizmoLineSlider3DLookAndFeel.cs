using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class GizmoLineSlider3DLookAndFeel
    {
        [SerializeField]
        private GizmoShadeMode _shadeMode;
        [SerializeField]
        private GizmoLine3DType _lineType;
        [SerializeField]
        private GizmoFillMode3D _fillMode;
        [SerializeField]
        private float _length;
        [SerializeField]
        private float _scale;
        [SerializeField]
        private bool _useZoomFactor;
        [SerializeField]
        private float _boxHeight;
        [SerializeField]
        private float _boxDepth;
        [SerializeField]
        private float _cylinderRadius;
        [SerializeField]
        private bool _isRotationArcVisible;
        [SerializeField]
        private GizmoRotationArc3DLookAndFeel _rotationArcLookAndFeel;
        [SerializeField]
        private Color _color;
        [SerializeField]
        private Color _hoveredColor;
        [SerializeField]
        private GizmoCap3DLookAndFeel _capLookAndFeel;

        public GizmoShadeMode ShadeMode
        {
            get
            {
                return _shadeMode;
            }
            set
            {
                _shadeMode = value;
            }
        }

        public GizmoLine3DType LineType
        {
            get
            {
                return _lineType;
            }
            set
            {
                _lineType = value;
            }
        }

        public GizmoFillMode3D FillMode
        {
            get
            {
                return _fillMode;
            }
            set
            {
                _fillMode = value;
            }
        }

        public float Length { get => default; set { } }
        public float Scale { get => default; set { } }

        public bool UseZoomFactor
        {
            get
            {
                return _useZoomFactor;
            }
            set
            {
                _useZoomFactor = value;
            }
        }

        public bool IsRotationArcVisible
        {
            get
            {
                return _isRotationArcVisible;
            }
            set
            {
                _isRotationArcVisible = value;
            }
        }

        public GizmoRotationArc3DLookAndFeel RotationArcLookAndFeel => _rotationArcLookAndFeel;
        public GizmoCap3DLookAndFeel CapLookAndFeel => _capLookAndFeel;
        public float BoxHeight { get => default; set { } }
        public float BoxDepth { get => default; set { } }
        public float CylinderRadius { get => default; set { } }

        public Color Color
        {
            get
            {
                return _color;
            }
            set
            {
                _color = value;
            }
        }

        public Color HoveredColor
        {
            get
            {
                return _hoveredColor;
            }
            set
            {
                _hoveredColor = value;
            }
        }

        public GizmoLineSlider3DLookAndFeel() { }
    }
}
