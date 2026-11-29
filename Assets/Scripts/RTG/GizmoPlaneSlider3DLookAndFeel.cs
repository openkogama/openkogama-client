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

        public GizmoShadeMode ShadeMode { get => default; set { } }
        public GizmoPlane3DType PlaneType { get => default; set { } }
        public float Scale { get => default; set { } }
        public bool UseZoomFactor { get => default; set { } }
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
        public Color Color { get => default; set { } }
        public Color HoveredColor { get => default; set { } }
        public Color BorderColor { get => default; set { } }
        public Color HoveredBorderColor { get => default; set { } }
        public GizmoShadeMode BorderShadeMode { get => default; set { } }
        public GizmoFillMode3D BorderFillMode { get => default; set { } }
        public GizmoQuad3DBorderType QuadBorderType { get => default; set { } }
        public GizmoCircle3DBorderType CircleBorderType { get => default; set { } }
        public GizmoRATriangle3DBorderType RATriangleBorderType { get => default; set { } }
        public bool IsRotationArcVisible { get => default; set { } }
        public GizmoRotationArc3DLookAndFeel RotationArcLookAndFeel { get => default; }

        public GizmoPlaneSlider3DLookAndFeel() { }
    }
}
