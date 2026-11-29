using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class MoveGizmoLookAndFeel2D : Settings
    {
        [SerializeField]
        private GizmoPlaneSlider2DLookAndFeel _dblSliderLookAndFeel;
        [SerializeField]
        private GizmoLineSlider2DLookAndFeel[] _sglSliderLookAndFeel;
        [SerializeField]
        private bool _isDblSliderVisible;
        [SerializeField]
        private bool[] _sglSliderVis;
        [SerializeField]
        private bool[] _sglSliderCapVis;

        public float Scale { get => default; }
        public float SliderLength { get => default; }
        public float BoxSliderThickness { get => default; }
        public float SliderArrowCapHeight { get => default; }
        public float SliderArrowCapBaseRadius { get => default; }
        public float SliderQuadCapWidth { get => default; }
        public float SliderQuadCapHeight { get => default; }
        public float SliderCircleCapRadius { get => default; }
        public float DblSliderQuadWidth { get => default; }
        public float DblSliderQuadHeight { get => default; }
        public float DblSliderCircleRadius { get => default; }
        public Color XColor { get => default; }
        public Color YColor { get => default; }
        public Color XBorderColor { get => default; }
        public Color YBorderColor { get => default; }
        public Color DblSliderColor { get => default; }
        public Color DblSliderBorderColor { get => default; }
        public Color DblSliderHoveredColor { get => default; }
        public Color DblSliderHoveredBorderColor { get => default; }
        public bool IsDblSliderVisible { get => default; }
        public Color SliderHoveredColor { get => default; }
        public Color SliderHoveredBorderColor { get => default; }
        public GizmoFillMode2D SliderFillMode { get => default; }
        public GizmoFillMode2D SliderCapFillMode { get => default; }
        public GizmoFillMode2D DblSliderFillMode { get => default; }
        public GizmoCap2DType SliderCapType { get => default; }
        public GizmoLine2DType SliderLineType { get => default; }
        public GizmoPlane2DType DblSliderPlaneType { get => default; }

        public MoveGizmoLookAndFeel2D() { }

        public bool IsDblSliderPlaneTypeAllowed(GizmoPlane2DType planeType) { return default; }
        public List<Enum> GetAllowedDblSliderPlaneTypes() { return default; }
        public void SetDblSliderVisible(bool isVisible) { }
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
        public void SetDblSliderFillMode(GizmoFillMode2D fillMode) { }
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
        public void SetDblSliderPlaneType(GizmoPlane2DType sliderType) { }
        public void SetDblSliderQuadWidth(float width) { }
        public void SetDblSliderQuadHeight(float height) { }
        public void SetDblSliderCircleRadius(float radius) { }
        public void SetDblSliderColor(Color color) { }
        public void SetDblSliderBorderColor(Color color) { }
        public void SetDblSliderHoveredColor(Color color) { }
        public void SetDblSliderHoveredBorderColor(Color color) { }
        public void SetScale(float scale) { }
        public void ConnectSliderLookAndFeel(GizmoLineSlider2D slider, int axisIndex, AxisSign axisSign) { }
        public void ConnectDblSliderLookAndFeel(GizmoPlaneSlider2D slider) { }
        private GizmoLineSlider2DLookAndFeel GetSliderLookAndFeel(int axisIndex, AxisSign axisSign) { return default; }
    }
}
