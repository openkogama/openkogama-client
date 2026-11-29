using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class MoveGizmoLookAndFeel3D : Settings
    {
        [SerializeField]
        private bool _isMidCapVisible;
        [SerializeField]
        private GizmoCap3DLookAndFeel _midCapLookAndFeel;
        [SerializeField]
        private GizmoCap2DLookAndFeel _vertSnapCapLookAndFeel;
        [SerializeField]
        private bool[] _sglSliderVis;
        [SerializeField]
        private bool[] _sglSliderCapVis;
        [SerializeField]
        private bool[] _dblSliderVis;
        [SerializeField]
        private GizmoLineSlider3DLookAndFeel[] _sglSlidersLookAndFeel;
        [SerializeField]
        private GizmoPlaneSlider3DLookAndFeel[] _dblSlidersLookAndFeel;

        public float Scale { get => default; }
        public bool UseZoomFactor { get => default; }
        public float SliderLength { get => default; }
        public float BoxSliderHeight { get => default; }
        public float BoxSliderDepth { get => default; }
        public float CylinderSliderRadius { get => default; }
        public float SliderBoxCapWidth { get => default; }
        public float SliderBoxCapHeight { get => default; }
        public float SliderBoxCapDepth { get => default; }
        public float SliderConeCapHeight { get => default; }
        public float SliderConeCapBaseRadius { get => default; }
        public float SliderPyramidCapWidth { get => default; }
        public float SliderPyramidCapHeight { get => default; }
        public float SliderPyramidCapDepth { get => default; }
        public float SliderTriPrismCapWidth { get => default; }
        public float SliderTriPrismCapHeight { get => default; }
        public float SliderTriPrismCapDepth { get => default; }
        public float SliderSphereCapRadius { get => default; }
        public GizmoFillMode3D SliderFillMode { get => default; }
        public GizmoFillMode3D SliderCapFillMode { get => default; }
        public GizmoCap3DType SliderCapType { get => default; }
        public GizmoShadeMode SliderShadeMode { get => default; }
        public GizmoShadeMode SliderCapShadeMode { get => default; }
        public GizmoLine3DType SliderLineType { get => default; }
        public Color XColor { get => default; }
        public Color YColor { get => default; }
        public Color ZColor { get => default; }
        public float DblSliderSize { get => default; }
        public float DblSliderBorderBoxHeight { get => default; }
        public float DblSliderBorderBoxDepth { get => default; }
        public float DblSliderFillAlpha { get => default; }
        public GizmoShadeMode DblSliderBorderShadeMode { get => default; }
        public GizmoQuad3DBorderType DblSliderBorderType { get => default; }
        public GizmoFillMode3D DblSliderBorderFillMode { get => default; }
        public float VertSnapCapQuadWidth { get => default; }
        public float VertSnapCapQuadHeight { get => default; }
        public float VertSnapCapCircleRadius { get => default; }
        public Color VertSnapCapColor { get => default; }
        public Color VertSnapCapBorderColor { get => default; }
        public Color VertSnapCapHoveredColor { get => default; }
        public Color VertSnapCapHoveredBorderColor { get => default; }
        public GizmoFillMode2D VertSnapCapFillMode { get => default; }
        public GizmoCap2DType VertSnapCapType { get => default; }
        public bool IsMidCapVisible { get => default; set { } }
        public float MidCapBoxWidth { get => default; }
        public float MidCapBoxHeight { get => default; }
        public float MidCapBoxDepth { get => default; }
        public float MidCapSphereRadius { get => default; }
        public Color MidCapColor { get => default; }
        public GizmoFillMode3D MidCapFillMode { get => default; }
        public GizmoShadeMode MidCapShadeMode { get => default; }
        public GizmoCap3DType MidCapType { get => default; }
        public Color HoveredColor { get => default; }

        public MoveGizmoLookAndFeel3D() { }

        public bool IsVertSnapCapTypeAllowed(GizmoCap2DType capType) { return default; }
        public List<Enum> GetAllowedVertSnapCapTypes() { return default; }
        public void SetVertSnapCapType(GizmoCap2DType capType) { }
        public void SetVertSnapCapQuadWidth(float width) { }
        public void SetVertSnapCapQuadHeight(float height) { }
        public void SetVertSnapCapCircleRadius(float radius) { }
        public void SetVertSnapCapFillMode(GizmoFillMode2D fillMode) { }
        public void SetVertSnapCapColor(Color color) { }
        public void SetVertSnapCapBorderColor(Color color) { }
        public void SetVertSnapCapHoveredColor(Color color) { }
        public void SetVertSnapCapHoveredBorderColor(Color color) { }
        public bool IsMidCapTypeAllowed(GizmoCap3DType capType) { return default; }
        public List<Enum> GetAllowedMidCapTypes() { return default; }
        public void SetMidCapType(GizmoCap3DType capType) { }
        public void SetMidCapBoxWidth(float width) { }
        public void SetMidCapBoxHeight(float height) { }
        public void SetMidCapBoxDepth(float depth) { }
        public void SetMidCapSphereRadius(float radius) { }
        public void SetMidCapColor(Color color) { }
        public bool IsSliderVisible(int axisIndex, AxisSign axisSign) { return default; }
        public bool IsDblSliderVisible(PlaneId planeId) { return default; }
        public bool IsSliderCapVisible(int axisIndex, AxisSign axisSign) { return default; }
        public bool IsPositiveSliderVisible(int axisIndex) { return default; }
        public bool IsPositiveSliderCapVisible(int axisIndex) { return default; }
        public bool IsNegativeSliderVisible(int axisIndex) { return default; }
        public bool IsNegativeSliderCapVisible(int axisIndex) { return default; }
        public void SetSliderVisible(int axisIndex, AxisSign axisSign, bool isVisible) { }
        public void SetDblSliderVisible(PlaneId planeId, bool isVisible) { }
        public void SetSliderCapVisible(int axisIndex, AxisSign axisSign, bool isVisible) { }
        public void SetPositiveSliderVisible(int axisIndex, bool isVisible) { }
        public void SetPositiveCapVisible(int axisIndex, bool isVisible) { }
        public void SetNegativeSliderVisible(int axisIndex, bool isVisible) { }
        public void SetNegativeCapVisible(int axisIndex, bool isVisible) { }
        public void SetSliderLength(float axisLength) { }
        public void SetSliderLineType(GizmoLine3DType lineType) { }
        public void SetDblSliderBorderType(GizmoQuad3DBorderType borderType) { }
        public void SetDblSliderBorderBoxHeight(float height) { }
        public void SetDblSliderBorderBoxDepth(float depth) { }
        public void SetBoxSliderHeight(float height) { }
        public void SetBoxSliderDepth(float depth) { }
        public void SetCylinderSliderRadius(float radius) { }
        public void SetDblSliderSize(float size) { }
        public void SetScale(float scale) { }
        public void SetUseZoomFactor(bool useZoomFactor) { }
        public void SetAxisColor(int axisIndex, Color color) { }
        public void SetDblSliderFillAlpha(float alpha) { }
        public void SetHoveredColor(Color hoveredColor) { }
        public void SetSliderShadeMode(GizmoShadeMode shadeMode) { }
        public void SetSliderCapShadeMode(GizmoShadeMode shadeMode) { }
        public void SetMidCapShadeMode(GizmoShadeMode shadeMode) { }
        public void SetDblSliderBorderShadeMode(GizmoShadeMode shadeMode) { }
        public void SetSliderCapType(GizmoCap3DType capType) { }
        public void SetSliderFillMode(GizmoFillMode3D fillMode) { }
        public void SetSliderCapFillMode(GizmoFillMode3D fillMode) { }
        public void SetMidCapFillMode(GizmoFillMode3D fillMode) { }
        public void SetDblSliderBorderFillMode(GizmoFillMode3D fillMode) { }
        public void SetSliderBoxCapWidth(float width) { }
        public void SetSliderBoxCapHeight(float height) { }
        public void SetSliderBoxCapDepth(float depth) { }
        public void SetSliderConeCapHeight(float height) { }
        public void SetSliderConeCapBaseRadius(float radius) { }
        public void SetSliderPyramidCapWidth(float width) { }
        public void SetSliderPyramidCapHeight(float height) { }
        public void SetSliderPyramidCapDepth(float depth) { }
        public void SetSliderTriPrismCapWidth(float width) { }
        public void SetSliderTriPrismCapHeight(float height) { }
        public void SetSliderTriPrismCapDepth(float depth) { }
        public void SetSliderSphereCapRadius(float radius) { }
        public void ConnectSliderLookAndFeel(GizmoLineSlider3D slider, int axisIndex, AxisSign axisSign) { }
        public void ConnectDblSliderLookAndFeel(GizmoPlaneSlider3D dblSlider, PlaneId planeId) { }
        public void ConnectMidCapLookAndFeel(GizmoCap3D midCap) { }
        public void ConnectVertSnapCapLookAndFeel(GizmoCap2D vertSnapCap) { }
        private GizmoLineSlider3DLookAndFeel GetSglSliderLookAndFeel(int axisIndex, AxisSign axisSign) { return default; }
        private GizmoPlaneSlider3DLookAndFeel GetDblSliderLookAndFeel(PlaneId planeId) { return default; }
    }
}
