using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class GizmoPlaneSlider2DLookAndFeel
    {
        [SerializeField]
        private GizmoFillMode2D _fillMode;
        [SerializeField]
        private GizmoPlane2DType _planeType;
        [SerializeField]
        private float _scale;
        [SerializeField]
        private float _quadWidth;
        [SerializeField]
        private float _quadHeight;
        [SerializeField]
        private float _circleRadius;
        [SerializeField]
        private bool _isRotationArcVisible;
        [SerializeField]
        private GizmoRotationArc2DLookAndFeel _rotationArcLookAndFeel;
        [SerializeField]
        private Color _color;
        [SerializeField]
        private Color _hoveredColor;
        [SerializeField]
        private Color _borderColor;
        [SerializeField]
        private Color _hoveredBorderColor;
        [SerializeField]
        private GizmoQuad2DBorderType _quadBorderType;
        [SerializeField]
        private GizmoCircle2DBorderType _circleBorderType;
        [SerializeField]
        private GizmoPolygon2DBorderType _polygonBorderType;
        [SerializeField]
        private float _borderPolyThickness;

        public GizmoFillMode2D FillMode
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

        public GizmoPlane2DType PlaneType
        {
            get
            {
                return _planeType;
            }
            set
            {
                _planeType = value;
            }
        }

        public float Scale { get => default; set { } }
        public float QuadWidth { get => default; set { } }
        public float QuadHeight { get => default; set { } }
        public float CircleRadius { get => default; set { } }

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

        public GizmoRotationArc2DLookAndFeel RotationArcLookAndFeel => _rotationArcLookAndFeel;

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

        public Color BorderColor
        {
            get
            {
                return _borderColor;
            }
            set
            {
                _borderColor = value;
            }
        }

        public Color HoveredBorderColor
        {
            get
            {
                return _hoveredBorderColor;
            }
            set
            {
                _hoveredBorderColor = value;
            }
        }

        public GizmoQuad2DBorderType QuadBorderType
        {
            get
            {
                return _quadBorderType;
            }
            set
            {
                _quadBorderType = value;
            }
        }

        public GizmoCircle2DBorderType CircleBorderType
        {
            get
            {
                return _circleBorderType;
            }
            set
            {
                _circleBorderType = value;
            }
        }

        public GizmoPolygon2DBorderType PolygonBorderType
        {
            get
            {
                return _polygonBorderType;
            }
            set
            {
                _polygonBorderType = value;
            }
        }

        public float BorderPolyThickness { get => default; set { } }

        public GizmoPlaneSlider2DLookAndFeel() { }
    }
}
