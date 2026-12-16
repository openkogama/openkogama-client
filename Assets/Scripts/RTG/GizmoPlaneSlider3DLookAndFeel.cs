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
        private float _scale = 1f;
        [SerializeField]
        private bool _useZoomFactor = true;
        [SerializeField]
        private float _quadWidth = 1f;
        [SerializeField]
        private float _quadHeight = 1f;
        [SerializeField]
        private float _raTriangleXLength = 1f;
        [SerializeField]
        private float _raTriangleYLength = 1f;
        [SerializeField]
        private float _circleRadius = 0.5f;
        [SerializeField]
        private float _borderBoxHeight = 0.18f;
        [SerializeField]
        private float _borderBoxDepth = 0.18f;
        [SerializeField]
        private float _borderTorusThickness = 0.18f;
        [SerializeField]
        private int _numBorderTorusWireAxialSlices = 5;
        [SerializeField]
        private float _borderCylTorusWidth = 0.18f;
        [SerializeField]
        private float _borderCylTorusHeight = 0.18f;
        [SerializeField]
        private GizmoShadeMode _shadeMode = GizmoShadeMode.Flat;
        [SerializeField]
        private Color _color = Color.white;
        [SerializeField]
        private Color _hoveredColor = new Color(0.96470594f, 0.9490197f, 0.19607845f, 1f);
        [SerializeField]
        private Color _borderColor = Color.white;
        [SerializeField]
        private Color _hoveredBorderColor = new Color(0.96470594f, 0.9490197f, 0.19607845f, 1f);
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
        private bool _isRotationArcVisible = true;
        [SerializeField]
        private GizmoRotationArc3DLookAndFeel _rotationArcLookAndFeel = new GizmoRotationArc3DLookAndFeel();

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
