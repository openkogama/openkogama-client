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

        public GizmoFillMode2D FillMode { get => default; set { } }
        public GizmoPlane2DType PlaneType { get => default; set { } }
        public float Scale { get => default; set { } }
        public float QuadWidth { get => default; set { } }
        public float QuadHeight { get => default; set { } }
        public float CircleRadius { get => default; set { } }
        public bool IsRotationArcVisible { get => default; set { } }
        public GizmoRotationArc2DLookAndFeel RotationArcLookAndFeel { get => default; }
        public Color Color { get => default; set { } }
        public Color HoveredColor { get => default; set { } }
        public Color BorderColor { get => default; set { } }
        public Color HoveredBorderColor { get => default; set { } }
        public GizmoQuad2DBorderType QuadBorderType { get => default; set { } }
        public GizmoCircle2DBorderType CircleBorderType { get => default; set { } }
        public GizmoPolygon2DBorderType PolygonBorderType { get => default; set { } }
        public float BorderPolyThickness { get => default; set { } }

        public GizmoPlaneSlider2DLookAndFeel() { }
    }
}
