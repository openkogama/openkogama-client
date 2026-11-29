using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class GizmoLineSlider2DLookAndFeel
    {
        [SerializeField]
        private GizmoLine2DType _lineType;
        [SerializeField]
        private GizmoFillMode2D _fillMode;
        [SerializeField]
        private float _length;
        [SerializeField]
        private float _scale;
        [SerializeField]
        private float _boxThickness;
        [SerializeField]
        private bool _isRotationArcVisible;
        [SerializeField]
        private Color _color;
        [SerializeField]
        private Color _hoveredColor;
        [SerializeField]
        private Color _borderColor;
        [SerializeField]
        private Color _hoveredBorderColor;
        [SerializeField]
        private GizmoRotationArc2DLookAndFeel _rotationArcLookAndFeel;
        [SerializeField]
        private GizmoCap2DLookAndFeel _capLookAndFeel;

        public GizmoLine2DType LineType { get => default; set { } }
        public GizmoFillMode2D FillMode { get => default; set { } }
        public float Length { get => default; set { } }
        public float Scale { get => default; set { } }
        public GizmoCap2DLookAndFeel CapLookAndFeel { get => default; }
        public float BoxThickness { get => default; set { } }
        public bool IsRotationArcVisible { get => default; set { } }
        public Color Color { get => default; set { } }
        public Color HoveredColor { get => default; set { } }
        public Color BorderColor { get => default; set { } }
        public Color HoveredBorderColor { get => default; set { } }
        public GizmoRotationArc2DLookAndFeel RotationArcLookAndFeel { get => default; }

        public GizmoLineSlider2DLookAndFeel() { }
    }
}
