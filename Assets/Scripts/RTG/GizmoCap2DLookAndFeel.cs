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

        public GizmoCap2DType CapType
        {
            get
            {
                return _capType;
            }
            set
            {
                _capType = value;
            }
        }

        public float Scale { get => default; set { } }

        public float CircleRadius
        {
            get
            {
                return _circleRadius;
            }
            set
            {
                _circleRadius = value;
            }
        }

        public float QuadWidth { get => default; set { } }
        public float QuadHeight { get => default; set { } }
        public float ArrowBaseRadius { get => default; set { } }
        public float ArrowHeight { get => default; set { } }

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

        public GizmoCap2DLookAndFeel() { }
    }
}
