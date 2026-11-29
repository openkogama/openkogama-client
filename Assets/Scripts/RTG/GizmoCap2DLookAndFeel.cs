using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class GizmoCap2DLookAndFeel
    {
        [SerializeField]
        private GizmoFillMode2D _fillMode;
        [SerializeField]
        private GizmoCap2DType _capType;
        [SerializeField]
        private float _scale;
        [SerializeField]
        private float _circleRadius;
        [SerializeField]
        private float _quadWidth;
        [SerializeField]
        private float _quadHeight;
        [SerializeField]
        private float _arrowBaseRadius;
        [SerializeField]
        private float _arrowHeight;
        [SerializeField]
        private Color _color;
        [SerializeField]
        private Color _hoveredColor;
        [SerializeField]
        private Color _borderColor;
        [SerializeField]
        private Color _hoveredBorderColor;

        public GizmoFillMode2D FillMode { get => default; set { } }
        public GizmoCap2DType CapType { get => default; set { } }
        public float Scale { get => default; set { } }
        public float CircleRadius { get => default; set { } }
        public float QuadWidth { get => default; set { } }
        public float QuadHeight { get => default; set { } }
        public float ArrowBaseRadius { get => default; set { } }
        public float ArrowHeight { get => default; set { } }
        public Color Color { get => default; set { } }
        public Color HoveredColor { get => default; set { } }
        public Color BorderColor { get => default; set { } }
        public Color HoveredBorderColor { get => default; set { } }

        public GizmoCap2DLookAndFeel() { }
    }
}
