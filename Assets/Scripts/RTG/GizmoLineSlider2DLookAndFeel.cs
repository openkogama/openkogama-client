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
        private float _length = 50f;
        [SerializeField]
        private float _scale = 1f;
        [SerializeField]
        private float _boxThickness = 3f;
        [SerializeField]
        private bool _isRotationArcVisible = true;
        [SerializeField]
        private Color _color = Color.white;
        [SerializeField]
        private Color _hoveredColor = new Color(0.96470594f, 0.9490197f, 0.19607845f, 1f);
        [SerializeField]
        private Color _borderColor = Color.white;
        [SerializeField]
        private Color _hoveredBorderColor = new Color(0.96470594f, 0.9490197f, 0.19607845f, 1f);
        [SerializeField]
        private GizmoRotationArc2DLookAndFeel _rotationArcLookAndFeel = new GizmoRotationArc2DLookAndFeel();
        [SerializeField]
        private GizmoCap2DLookAndFeel _capLookAndFeel = new GizmoCap2DLookAndFeel();

        public GizmoLine2DType LineType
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

        public float Length { get => default; set { } }
        public float Scale { get => default; set { } }
        public GizmoCap2DLookAndFeel CapLookAndFeel => _capLookAndFeel;
        public float BoxThickness { get => default; set { } }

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

        public GizmoRotationArc2DLookAndFeel RotationArcLookAndFeel => _rotationArcLookAndFeel;

        public GizmoLineSlider2DLookAndFeel() { }
    }
}
