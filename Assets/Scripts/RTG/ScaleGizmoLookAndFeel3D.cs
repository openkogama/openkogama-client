using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class ScaleGizmoLookAndFeel3D : Settings
    {
        [SerializeField]
        private GizmoCap3DLookAndFeel _midCapLookAndFeel;
        [SerializeField]
        private bool[] _sglSliderVis;
        [SerializeField]
        private bool[] _sglSliderCapVis;
        [SerializeField]
        private bool[] _dblSliderVis;
        [SerializeField]
        private GizmoScaleGuideLookAndFeel _scaleGuideLookAndFeel;
        [SerializeField]
        private bool _isScaleGuideVisible;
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
        public float DblSliderFillAlpha { get => default; }
        public float MidCapBoxWidth { get => default; }
        public float MidCapBoxHeight { get => default; }
        public float MidCapBoxDepth { get => default; }
        public float MidCapSphereRadius { get => default; }
        public GizmoCap3DType MidCapType { get => default; }
        public GizmoShadeMode MidCapShadeMode { get => default; }
        public GizmoFillMode3D MidCapFillMode { get => default; }
        public Color MidCapColor { get => default; }
        public Color HoveredColor { get => default; }
        public bool IsScaleGuideVisible { get => default; }
        public float ScaleGuideAxisLength { get => default; }

        public ScaleGizmoLookAndFeel3D() { }

        public void SetScaleGuideVisible(bool isVisible) { }
        public bool IsDblSliderVisible(PlaneId planeId) { return default; }
        public void SetDblSliderVisible(PlaneId planeId, bool isVisible) { }
        public bool IsSliderVisible(int axisIndex, AxisSign axisSign) { return default; }
        public bool IsSliderCapVisible(int axisIndex, AxisSign axisSign) { return default; }
        public bool IsPositiveSliderVisible(int axisIndex) { return default; }
        public bool IsPositiveSliderCapVisible(int axisIndex) { return default; }
        public bool IsNegativeSliderVisible(int axisIndex) { return default; }
        public bool IsNegativeSliderCapVisible(int axisIndex) { return default; }
        public void SetSliderVisible(int axisIndex, AxisSign axisSign, bool isVisible) { }
        public void SetSliderCapVisible(int axisIndex, AxisSign axisSign, bool isVisible) { }
        public void SetPositiveSliderVisible(int axisIndex, bool isVisible) { }
        public void SetPositiveCapVisible(int axisIndex, bool isVisible) { }
        public void SetNegativeSliderVisible(int axisIndex, bool isVisible) { }
        public void SetNegativeCapVisible(int axisIndex, bool isVisible) { }
        public void SetSliderLength(float axisLength) { }
        public void SetSliderLineType(GizmoLine3DType lineType) { }
        public void SetBoxSliderHeight(float height) { }
        public void SetBoxSliderDepth(float depth) { }
        public void SetCylinderSliderRadius(float radius) { }
        public void SetScale(float scale) { }
        public void SetUseZoomFactor(bool useZoomFactor) { }
        public void SetScaleGuideAxisLength(float length) { }
        public void SetAxisColor(int axisIndex, Color color) { }
        public void SetDblSliderFillAlpha(float alpha) { }
        public void SetMidCapColor(Color color) { }
        public void SetHoveredColor(Color hoveredColor) { }
        public void SetSliderShadeMode(GizmoShadeMode shadeMode) { }
        public void SetSliderCapShadeMode(GizmoShadeMode shadeMode) { }
        public void SetMidCapShadeMode(GizmoShadeMode shadeMode) { }
        public void SetSliderCapType(GizmoCap3DType capType) { }
        public void SetMidCapType(GizmoCap3DType capType) { }
        public bool IsMidCapTypeAllowed(GizmoCap3DType capType) { return default; }
        public List<Enum> GetAllowedMidCapTypes() { return default; }
        public void SetSliderFillMode(GizmoFillMode3D fillMode) { }
        public void SetSliderCapFillMode(GizmoFillMode3D fillMode) { }
        public void SetMidCapFillMode(GizmoFillMode3D fillMode) { }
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
        public void SetMidCapBoxWidth(float width) { }
        public void SetMidCapBoxHeight(float height) { }
        public void SetMidCapBoxDepth(float depth) { }
        public void SetMidCapSphereRadius(float radius) { }
        public void SetDblSliderSize(float size) { }
        public void ConnectSliderLookAndFeel(GizmoLineSlider3D slider, int axisIndex, AxisSign axisSign) { }
        public void ConnectMidCapLookAndFeel(GizmoCap3D cap) { }
        public void ConnectDblSliderLookAndFeel(GizmoPlaneSlider3D slider, PlaneId planeId) { }
        public void ConnectGizmoScaleGuideLookAndFeel(GizmoScaleGuide scaleGuide) { }
        private GizmoLineSlider3DLookAndFeel GetSglSliderLookAndFeel(int axisIndex, AxisSign axisSign) { return default; }
        private GizmoPlaneSlider3DLookAndFeel GetDblSliderLookAndFeel(PlaneId planeId) { return default; }
    }
}
