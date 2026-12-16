using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class ScaleGizmoLookAndFeel3D : Settings
    {
        [SerializeField]
        private GizmoCap3DLookAndFeel _midCapLookAndFeel = new GizmoCap3DLookAndFeel();
        [SerializeField]
        private bool[] _sglSliderVis = new bool[6];
        [SerializeField]
        private bool[] _sglSliderCapVis = new bool[6];
        [SerializeField]
        private bool[] _dblSliderVis = new bool[3];
        [SerializeField]
        private GizmoScaleGuideLookAndFeel _scaleGuideLookAndFeel = new GizmoScaleGuideLookAndFeel();
        [SerializeField]
        private bool _isScaleGuideVisible = true;
        [SerializeField]
        private GizmoLineSlider3DLookAndFeel[] _sglSlidersLookAndFeel = new GizmoLineSlider3DLookAndFeel[6];
        [SerializeField]
        private GizmoPlaneSlider3DLookAndFeel[] _dblSlidersLookAndFeel = new GizmoPlaneSlider3DLookAndFeel[3];

        public float Scale => _midCapLookAndFeel.Scale;
        public bool UseZoomFactor => _midCapLookAndFeel.UseZoomFactor;
        public float SliderLength => _sglSlidersLookAndFeel[0].Length;
        public float BoxSliderHeight => _sglSlidersLookAndFeel[0].BoxHeight;
        public float BoxSliderDepth => _sglSlidersLookAndFeel[0].BoxDepth;
        public float CylinderSliderRadius => _sglSlidersLookAndFeel[0].CylinderRadius;
        public float SliderBoxCapWidth => _sglSlidersLookAndFeel[0].CapLookAndFeel.BoxWidth;
        public float SliderBoxCapHeight => _sglSlidersLookAndFeel[0].CapLookAndFeel.BoxHeight;
        public float SliderBoxCapDepth => _sglSlidersLookAndFeel[0].CapLookAndFeel.BoxDepth;
        public float SliderConeCapHeight => _sglSlidersLookAndFeel[0].CapLookAndFeel.ConeHeight;
        public float SliderConeCapBaseRadius => _sglSlidersLookAndFeel[0].CapLookAndFeel.ConeRadius;
        public float SliderPyramidCapWidth => _sglSlidersLookAndFeel[0].CapLookAndFeel.PyramidWidth;
        public float SliderPyramidCapHeight => _sglSlidersLookAndFeel[0].CapLookAndFeel.PyramidHeight;
        public float SliderPyramidCapDepth => _sglSlidersLookAndFeel[0].CapLookAndFeel.PyramidDepth;
        public float SliderTriPrismCapWidth => _sglSlidersLookAndFeel[0].CapLookAndFeel.TrPrismWidth;
        public float SliderTriPrismCapHeight => _sglSlidersLookAndFeel[0].CapLookAndFeel.TrPrismHeight;
        public float SliderTriPrismCapDepth => _sglSlidersLookAndFeel[0].CapLookAndFeel.TrPrismDepth;
        public float SliderSphereCapRadius => _sglSlidersLookAndFeel[0].CapLookAndFeel.SphereRadius;
        public GizmoFillMode3D SliderFillMode => _sglSlidersLookAndFeel[0].FillMode;
        public GizmoFillMode3D SliderCapFillMode => _sglSlidersLookAndFeel[0].CapLookAndFeel.FillMode;
        public GizmoCap3DType SliderCapType => _sglSlidersLookAndFeel[0].CapLookAndFeel.CapType;
        public GizmoShadeMode SliderShadeMode => _sglSlidersLookAndFeel[0].ShadeMode;
        public GizmoShadeMode SliderCapShadeMode => _sglSlidersLookAndFeel[0].CapLookAndFeel.ShadeMode;
        public GizmoLine3DType SliderLineType => _sglSlidersLookAndFeel[0].LineType;
        public Color XColor { get => default; }
        public Color YColor { get => default; }
        public Color ZColor { get => default; }
        public float DblSliderSize => _dblSlidersLookAndFeel[0].RATriangleXLength;
        public float DblSliderFillAlpha { get => default; }
        public float MidCapBoxWidth => _midCapLookAndFeel.BoxWidth;
        public float MidCapBoxHeight => _midCapLookAndFeel.BoxHeight;
        public float MidCapBoxDepth => _midCapLookAndFeel.BoxDepth;
        public float MidCapSphereRadius => _midCapLookAndFeel.SphereRadius;
        public GizmoCap3DType MidCapType => _midCapLookAndFeel.CapType;
        public GizmoShadeMode MidCapShadeMode => _midCapLookAndFeel.ShadeMode;
        public GizmoFillMode3D MidCapFillMode => _midCapLookAndFeel.FillMode;
        public Color MidCapColor { get => default; }
        public Color HoveredColor { get => default; }
        public bool IsScaleGuideVisible => _isScaleGuideVisible;
        public float ScaleGuideAxisLength => _scaleGuideLookAndFeel.AxisLength;

        public ScaleGizmoLookAndFeel3D() { }

        public void SetScaleGuideVisible(bool isVisible)
        {
            _isScaleGuideVisible = isVisible;
        }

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

        public void SetMidCapShadeMode(GizmoShadeMode shadeMode)
        {
            _midCapLookAndFeel.ShadeMode = shadeMode;
        }

        public void SetSliderCapType(GizmoCap3DType capType) { }
        public void SetMidCapType(GizmoCap3DType capType) { }
        public bool IsMidCapTypeAllowed(GizmoCap3DType capType) { return default; }
        public List<Enum> GetAllowedMidCapTypes() { return default; }
        public void SetSliderFillMode(GizmoFillMode3D fillMode) { }
        public void SetSliderCapFillMode(GizmoFillMode3D fillMode) { }

        public void SetMidCapFillMode(GizmoFillMode3D fillMode)
        {
            _midCapLookAndFeel.FillMode = fillMode;
        }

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

        public void ConnectMidCapLookAndFeel(GizmoCap3D cap)
        {
            cap.SharedLookAndFeel = _midCapLookAndFeel;
        }

        public void ConnectDblSliderLookAndFeel(GizmoPlaneSlider3D slider, PlaneId planeId) { }

        public void ConnectGizmoScaleGuideLookAndFeel(GizmoScaleGuide scaleGuide)
        {
            scaleGuide.SharedLookAndFeel = _scaleGuideLookAndFeel;
        }

        private GizmoLineSlider3DLookAndFeel GetSglSliderLookAndFeel(int axisIndex, AxisSign axisSign) { return default; }
        private GizmoPlaneSlider3DLookAndFeel GetDblSliderLookAndFeel(PlaneId planeId) { return default; }
    }
}
