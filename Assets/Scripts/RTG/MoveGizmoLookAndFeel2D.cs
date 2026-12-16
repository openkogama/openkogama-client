using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class MoveGizmoLookAndFeel2D : Settings
    {
        [SerializeField]
        private GizmoPlaneSlider2DLookAndFeel _dblSliderLookAndFeel = new GizmoPlaneSlider2DLookAndFeel();
        [SerializeField]
        private GizmoLineSlider2DLookAndFeel[] _sglSliderLookAndFeel = new GizmoLineSlider2DLookAndFeel[4];
        [SerializeField]
        private bool _isDblSliderVisible = true;
        [SerializeField]
        private bool[] _sglSliderVis = new bool[4];
        [SerializeField]
        private bool[] _sglSliderCapVis = new bool[4];

        public float Scale => _sglSliderLookAndFeel[0].Scale;
        public float SliderLength => _sglSliderLookAndFeel[0].Length;
        public float BoxSliderThickness => _sglSliderLookAndFeel[0].BoxThickness;
        public float SliderArrowCapHeight => _sglSliderLookAndFeel[0].CapLookAndFeel.ArrowHeight;
        public float SliderArrowCapBaseRadius => _sglSliderLookAndFeel[0].CapLookAndFeel.ArrowBaseRadius;
        public float SliderQuadCapWidth => _sglSliderLookAndFeel[0].CapLookAndFeel.QuadWidth;
        public float SliderQuadCapHeight => _sglSliderLookAndFeel[0].CapLookAndFeel.QuadHeight;
        public float SliderCircleCapRadius => _sglSliderLookAndFeel[0].CapLookAndFeel.CircleRadius;
        public float DblSliderQuadWidth => _dblSliderLookAndFeel.QuadWidth;
        public float DblSliderQuadHeight => _dblSliderLookAndFeel.QuadHeight;
        public float DblSliderCircleRadius => _dblSliderLookAndFeel.CircleRadius;
        public Color XColor { get => default; }
        public Color YColor { get => default; }
        public Color XBorderColor { get => default; }
        public Color YBorderColor { get => default; }
        public Color DblSliderColor { get => default; }
        public Color DblSliderBorderColor { get => default; }
        public Color DblSliderHoveredColor { get => default; }
        public Color DblSliderHoveredBorderColor { get => default; }
        public bool IsDblSliderVisible => _isDblSliderVisible;
        public Color SliderHoveredColor { get => default; }
        public Color SliderHoveredBorderColor { get => default; }
        public GizmoFillMode2D SliderFillMode => _sglSliderLookAndFeel[0].FillMode;
        public GizmoFillMode2D SliderCapFillMode => _sglSliderLookAndFeel[0].CapLookAndFeel.FillMode;
        public GizmoFillMode2D DblSliderFillMode => _dblSliderLookAndFeel.FillMode;
        public GizmoCap2DType SliderCapType => _sglSliderLookAndFeel[0].CapLookAndFeel.CapType;
        public GizmoLine2DType SliderLineType => _sglSliderLookAndFeel[0].LineType;
        public GizmoPlane2DType DblSliderPlaneType => _dblSliderLookAndFeel.PlaneType;

        public MoveGizmoLookAndFeel2D() { }

        public bool IsDblSliderPlaneTypeAllowed(GizmoPlane2DType planeType) { return default; }
        public List<Enum> GetAllowedDblSliderPlaneTypes() { return default; }

        public void SetDblSliderVisible(bool isVisible)
        {
            _isDblSliderVisible = isVisible;
        }

        public bool IsSliderVisible(int axisIndex, AxisSign axisSign) { return default; }
        public bool IsPositiveSliderVisible(int axisIndex) { return default; }
        public bool IsNegativeSliderVisible(int axisIndex) { return default; }
        public void SetSliderVisible(int axisIndex, AxisSign axisSign, bool isVisible) { }
        public bool IsSliderCapVisible(int axisIndex, AxisSign axisSign) { return default; }
        public bool IsPositiveSliderCapVisible(int axisIndex) { return default; }
        public bool IsNegativeSliderCapVisible(int axisIndex) { return default; }
        public void SetSliderCapVisible(int axisIndex, AxisSign axisSign, bool isVisible) { }
        public void SetAxisColor(int axisIndex, Color color) { }
        public void SetAxisBorderColor(int axisIndex, Color color) { }
        public void SetSliderHoveredFillColor(Color color) { }
        public void SetSliderHoveredBorderColor(Color color) { }
        public void SetSliderFillMode(GizmoFillMode2D fillMode) { }

        public void SetDblSliderFillMode(GizmoFillMode2D fillMode)
        {
            _dblSliderLookAndFeel.FillMode = fillMode;
        }

        public void SetSliderCapFillMode(GizmoFillMode2D fillMode) { }
        public void SetSliderLineType(GizmoLine2DType lineType) { }
        public void SetBoxSliderThickness(float thickness) { }
        public void SetSliderLength(float length) { }
        public void SetSliderCapType(GizmoCap2DType capType) { }
        public void SetSliderArrowCapBaseRadius(float radius) { }
        public void SetSliderArrowCapHeight(float height) { }
        public void SetSliderQuadCapWidth(float width) { }
        public void SetSliderQuadCapHeight(float height) { }
        public void SetSliderCircleCapRadius(float radius) { }

        public void SetDblSliderPlaneType(GizmoPlane2DType sliderType)
        {
            _dblSliderLookAndFeel.PlaneType = sliderType;
        }

        public void SetDblSliderQuadWidth(float width) { }
        public void SetDblSliderQuadHeight(float height) { }
        public void SetDblSliderCircleRadius(float radius) { }
        public void SetDblSliderColor(Color color) { }
        public void SetDblSliderBorderColor(Color color) { }
        public void SetDblSliderHoveredColor(Color color) { }
        public void SetDblSliderHoveredBorderColor(Color color) { }
        public void SetScale(float scale) { }
        public void ConnectSliderLookAndFeel(GizmoLineSlider2D slider, int axisIndex, AxisSign axisSign) { }

        public void ConnectDblSliderLookAndFeel(GizmoPlaneSlider2D slider)
        {
            slider.SharedLookAndFeel = _dblSliderLookAndFeel;
        }

        private GizmoLineSlider2DLookAndFeel GetSliderLookAndFeel(int axisIndex, AxisSign axisSign) { return default; }
    }
}
