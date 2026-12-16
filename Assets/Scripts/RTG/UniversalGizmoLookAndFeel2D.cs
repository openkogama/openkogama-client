using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class UniversalGizmoLookAndFeel2D : Settings
    {
        [SerializeField]
        private UniversalGizmoSettingsCategory _displayCategory;
        [SerializeField]
        private GizmoPlaneSlider2DLookAndFeel _mvDblSliderLookAndFeel = new GizmoPlaneSlider2DLookAndFeel();
        [SerializeField]
        private GizmoLineSlider2DLookAndFeel[] _mvSglSliderLookAndFeel = new GizmoLineSlider2DLookAndFeel[4];
        [SerializeField]
        private bool _isMvDblSliderVisible = true;
        [SerializeField]
        private bool[] _mvSglSliderVis = new bool[4];
        [SerializeField]
        private bool[] _mvSglSliderCapVis = new bool[4];

        public float MvScale => _mvSglSliderLookAndFeel[0].Scale;
        public float MvSliderLength => _mvSglSliderLookAndFeel[0].Length;
        public float MvBoxSliderThickness => _mvSglSliderLookAndFeel[0].BoxThickness;
        public float MvSliderArrowCapHeight => _mvSglSliderLookAndFeel[0].CapLookAndFeel.ArrowHeight;
        public float MvSliderArrowCapBaseRadius => _mvSglSliderLookAndFeel[0].CapLookAndFeel.ArrowBaseRadius;
        public float MvSliderQuadCapWidth => _mvSglSliderLookAndFeel[0].CapLookAndFeel.QuadWidth;
        public float MvSliderQuadCapHeight => _mvSglSliderLookAndFeel[0].CapLookAndFeel.QuadHeight;
        public float MvSliderCircleCapRadius => _mvSglSliderLookAndFeel[0].CapLookAndFeel.CircleRadius;
        public float MvDblSliderQuadWidth => _mvDblSliderLookAndFeel.QuadWidth;
        public float MvDblSliderQuadHeight => _mvDblSliderLookAndFeel.QuadHeight;
        public float MvDblSliderCircleRadius => _mvDblSliderLookAndFeel.CircleRadius;
        public Color MvXColor { get => default; }
        public Color MvYColor { get => default; }
        public Color MvXBorderColor { get => default; }
        public Color MvYBorderColor { get => default; }
        public Color MvDblSliderColor { get => default; }
        public Color MvDblSliderBorderColor { get => default; }
        public Color MvDblSliderHoveredColor { get => default; }
        public Color MvDblSliderHoveredBorderColor { get => default; }
        public bool IsMvDblSliderVisible => _isMvDblSliderVisible;
        public Color MvSliderHoveredColor { get => default; }
        public Color MvSliderHoveredBorderColor { get => default; }
        public GizmoFillMode2D MvSliderFillMode => _mvSglSliderLookAndFeel[0].FillMode;
        public GizmoFillMode2D MvSliderCapFillMode => _mvSglSliderLookAndFeel[0].CapLookAndFeel.FillMode;
        public GizmoFillMode2D MvDblSliderFillMode => _mvDblSliderLookAndFeel.FillMode;
        public GizmoCap2DType MvSliderCapType => _mvSglSliderLookAndFeel[0].CapLookAndFeel.CapType;
        public GizmoLine2DType MvSliderLineType => _mvSglSliderLookAndFeel[0].LineType;
        public GizmoPlane2DType MvDblSliderPlaneType => _mvDblSliderLookAndFeel.PlaneType;

        public UniversalGizmoSettingsCategory DisplayCategory
        {
            get
            {
                return _displayCategory;
            }
            set
            {
                _displayCategory = value;
            }
        }

        public UniversalGizmoLookAndFeel2D() { }

        public void SetMvDblSliderVisible(bool isVisible)
        {
            _isMvDblSliderVisible = isVisible;
        }

        public bool IsMvSliderVisible(int axisIndex, AxisSign axisSign) { return default; }
        public bool IsMvPositiveSliderVisible(int axisIndex) { return default; }
        public bool IsMvNegativeSliderVisible(int axisIndex) { return default; }
        public void SetMvSliderVisible(int axisIndex, AxisSign axisSign, bool isVisible) { }
        public bool IsMvSliderCapVisible(int axisIndex, AxisSign axisSign) { return default; }
        public bool IsMvPositiveSliderCapVisible(int axisIndex) { return default; }
        public bool IsMvNegativeSliderCapVisible(int axisIndex) { return default; }
        public void SetMvSliderCapVisible(int axisIndex, AxisSign axisSign, bool isVisible) { }
        public void SetMvAxisColor(int axisIndex, Color color) { }
        public void SetMvAxisBorderColor(int axisIndex, Color color) { }
        public void SetMvSliderHoveredFillColor(Color color) { }
        public void SetMvSliderHoveredBorderColor(Color color) { }
        public void SetMvSliderFillMode(GizmoFillMode2D fillMode) { }

        public void SetMvDblSliderFillMode(GizmoFillMode2D fillMode)
        {
            _mvDblSliderLookAndFeel.FillMode = fillMode;
        }

        public void SetMvSliderCapFillMode(GizmoFillMode2D fillMode) { }
        public void SetMvSliderLineType(GizmoLine2DType lineType) { }
        public void SetMvBoxSliderThickness(float thickness) { }
        public void SetMvSliderLength(float length) { }
        public void SetMvSliderCapType(GizmoCap2DType capType) { }
        public void SetMvSliderArrowCapBaseRadius(float radius) { }
        public void SetMvSliderArrowCapHeight(float height) { }
        public void SetMvSliderQuadCapWidth(float width) { }
        public void SetMvSliderQuadCapHeight(float height) { }
        public void SetMvSliderCircleCapRadius(float radius) { }

        public void SetMvDblSliderPlaneType(GizmoPlane2DType sliderType)
        {
            _mvDblSliderLookAndFeel.PlaneType = sliderType;
        }

        public void SetMvDblSliderQuadWidth(float width) { }
        public void SetMvDblSliderQuadHeight(float height) { }
        public void SetMvDblSliderCircleRadius(float radius) { }
        public void SetMvDblSliderColor(Color color) { }
        public void SetMvDblSliderBorderColor(Color color) { }
        public void SetMvDblSliderHoveredColor(Color color) { }
        public void SetMvDblSliderHoveredBorderColor(Color color) { }
        public void SetMvScale(float scale) { }
        public void ConnectMvSliderLookAndFeel(GizmoLineSlider2D slider, int axisIndex, AxisSign axisSign) { }

        public void ConnectMvDblSliderLookAndFeel(GizmoPlaneSlider2D slider)
        {
            slider.SharedLookAndFeel = _mvDblSliderLookAndFeel;
        }

        public void Inherit(MoveGizmoLookAndFeel2D lookAndFeel) { }
        private GizmoLineSlider2DLookAndFeel GetMvSliderLookAndFeel(int axisIndex, AxisSign axisSign) { return default; }
    }
}
