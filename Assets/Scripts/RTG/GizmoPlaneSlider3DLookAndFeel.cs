using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class GizmoPlaneSlider3DLookAndFeel
    {
        [SerializeField]
        private GizmoPlane3DType _planeType;
        [SerializeField]
        private float _scale;
        [SerializeField]
        private bool _useZoomFactor;
        [SerializeField]
        private float _quadWidth;
        [SerializeField]
        private float _quadHeight;
        [SerializeField]
        private float _raTriangleXLength;
        [SerializeField]
        private float _raTriangleYLength;
        [SerializeField]
        private float _circleRadius;
        [SerializeField]
        private float _borderBoxHeight;
        [SerializeField]
        private float _borderBoxDepth;
        [SerializeField]
        private float _borderTorusThickness;
        [SerializeField]
        private int _numBorderTorusWireAxialSlices;
        [SerializeField]
        private float _borderCylTorusWidth;
        [SerializeField]
        private float _borderCylTorusHeight;
        [SerializeField]
        private GizmoShadeMode _shadeMode;
        [SerializeField]
        private Color _color;
        [SerializeField]
        private Color _hoveredColor;
        [SerializeField]
        private Color _borderColor;
        [SerializeField]
        private Color _hoveredBorderColor;
        [SerializeField]
        private float _borderCircleCullAlphaScale;
        [SerializeField]
        private GizmoShadeMode _borderShadeMode;
        [SerializeField]
        private GizmoFillMode3D _borderFillMode;
        [SerializeField]
        private GizmoQuad3DBorderType _quadBorderType;
        [SerializeField]
        private GizmoRATriangle3DBorderType _raTriangleBorderType;
        [SerializeField]
        private GizmoCircle3DBorderType _circleBorderType;
        [SerializeField]
        private bool _isRotationArcVisible;
        [SerializeField]
        private GizmoRotationArc3DLookAndFeel _rotationArcLookAndFeel;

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

        public GizmoPlane3DType PlaneType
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

        public float QuadWidth { get => default; set { } }
        public float QuadHeight { get => default; set { } }
        public float RATriangleXLength { get => default; set { } }
        public float RATriangleYLength { get => default; set { } }
        public float CircleRadius { get => default; set { } }
        public float BorderCircleCullAlphaScale { get => default; set { } }
        public float BorderBoxHeight { get => default; set { } }
        public float BorderBoxDepth { get => default; set { } }
        public float BorderTorusThickness { get => default; set { } }
        public float BorderCylTorusWidth { get => default; set { } }
        public float BorderCylTorusHeight { get => default; set { } }
        public int NumBorderTorusWireAxialSlices { get => default; set { } }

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

        public GizmoShadeMode BorderShadeMode
        {
            get
            {
                return _borderShadeMode;
            }
            set
            {
                _borderShadeMode = value;
            }
        }

        public GizmoFillMode3D BorderFillMode
        {
            get
            {
                return _borderFillMode;
            }
            set
            {
                _borderFillMode = value;
            }
        }

        public GizmoQuad3DBorderType QuadBorderType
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

        public GizmoCircle3DBorderType CircleBorderType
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

        public GizmoRATriangle3DBorderType RATriangleBorderType
        {
            get
            {
                return _raTriangleBorderType;
            }
            set
            {
                _raTriangleBorderType = value;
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

        public GizmoPlaneSlider3DLookAndFeel() { }
    }
}
