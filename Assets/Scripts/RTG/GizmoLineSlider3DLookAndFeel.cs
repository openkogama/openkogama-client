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

        public GizmoShadeMode ShadeMode { get => default; set { } }
        public GizmoLine3DType LineType { get => default; set { } }
        public GizmoFillMode3D FillMode { get => default; set { } }
        public float Length { get => default; set { } }
        public float Scale { get => default; set { } }
        public bool UseZoomFactor { get => default; set { } }
        public bool IsRotationArcVisible { get => default; set { } }
        public GizmoRotationArc3DLookAndFeel RotationArcLookAndFeel { get => default; }
        public GizmoCap3DLookAndFeel CapLookAndFeel { get => default; }
        public float BoxHeight { get => default; set { } }
        public float BoxDepth { get => default; set { } }
        public float CylinderRadius { get => default; set { } }
        public Color Color { get => default; set { } }
        public Color HoveredColor { get => default; set { } }

        public GizmoLineSlider3DLookAndFeel() { }
    }
}
