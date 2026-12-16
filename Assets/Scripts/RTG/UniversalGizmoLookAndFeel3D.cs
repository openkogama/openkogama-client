using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class UniversalGizmoLookAndFeel3D : Settings
    {
        [SerializeField]
        private UniversalGizmoSettingsCategory _displayCategory;
        [SerializeField]
        private GizmoCap2DLookAndFeel _mvVertSnapCapLookAndFeel = new GizmoCap2DLookAndFeel();
        [SerializeField]
        private bool[] _mvSglSliderVis = new bool[6];
        [SerializeField]
        private bool[] _mvSglSliderCapVis = new bool[6];
        [SerializeField]
        private bool[] _mvDblSliderVis = new bool[3];
        [SerializeField]
        private GizmoLineSlider3DLookAndFeel[] _mvSglSlidersLookAndFeel = new GizmoLineSlider3DLookAndFeel[6];
        [SerializeField]
        private GizmoPlaneSlider3DLookAndFeel[] _mvDblSlidersLookAndFeel = new GizmoPlaneSlider3DLookAndFeel[3];
        [SerializeField]
        private bool _isRtMidCapVisible = true;
        [SerializeField]
        private GizmoCap3DLookAndFeel _rtMidCapLookAndFeel = new GizmoCap3DLookAndFeel();
        [SerializeField]
        private bool[] _rtAxesVis = new bool[3];
        [SerializeField]
        private GizmoPlaneSlider3DLookAndFeel[] _rtAxesLookAndFeel = new GizmoPlaneSlider3DLookAndFeel[3];
        [SerializeField]
        private bool _isRtCamLookSliderVisible = true;
        [SerializeField]
        private float _rtCamLookSliderRadiusOffset = 0.65f;
        [SerializeField]
        private GizmoPlaneSlider2DLookAndFeel _rtCamLookSliderLookAndFeel = new GizmoPlaneSlider2DLookAndFeel();
        [SerializeField]
        private GizmoCap3DLookAndFeel _scMidCapLookAndFeel = new GizmoCap3DLookAndFeel();
        [SerializeField]
        private bool[] _scSglSliderVis = new bool[6];
        [SerializeField]
        private bool[] _scSglSliderCapVis = new bool[6];
        [SerializeField]
        private bool[] _scDblSliderVis = new bool[3];
        [SerializeField]
        private bool _isScMidCapVisible = true;
        [SerializeField]
        private GizmoScaleGuideLookAndFeel _scScaleGuideLookAndFeel = new GizmoScaleGuideLookAndFeel();
        [SerializeField]
        private bool _isScScaleGuideVisible = true;
        [SerializeField]
        private GizmoLineSlider3DLookAndFeel[] _scSglSlidersLookAndFeel = new GizmoLineSlider3DLookAndFeel[6];
        [SerializeField]
        private GizmoPlaneSlider3DLookAndFeel[] _scDblSlidersLookAndFeel = new GizmoPlaneSlider3DLookAndFeel[3];

        public float MvScale => _mvSglSlidersLookAndFeel[0].Scale;
        public bool MvUseZoomFactor => _mvSglSlidersLookAndFeel[0].UseZoomFactor;
        public float MvSliderLength => _mvSglSlidersLookAndFeel[0].Length;
        public float MvBoxSliderHeight => _mvSglSlidersLookAndFeel[0].BoxHeight;
        public float MvBoxSliderDepth => _mvSglSlidersLookAndFeel[0].BoxDepth;
        public float MvCylinderSliderRadius => _mvSglSlidersLookAndFeel[0].CylinderRadius;
        public float MvSliderBoxCapWidth => _mvSglSlidersLookAndFeel[0].CapLookAndFeel.BoxWidth;
        public float MvSliderBoxCapHeight => _mvSglSlidersLookAndFeel[0].CapLookAndFeel.BoxHeight;
        public float MvSliderBoxCapDepth => _mvSglSlidersLookAndFeel[0].CapLookAndFeel.BoxDepth;
        public float MvSliderConeCapHeight => _mvSglSlidersLookAndFeel[0].CapLookAndFeel.ConeHeight;
        public float MvSliderConeCapBaseRadius => _mvSglSlidersLookAndFeel[0].CapLookAndFeel.ConeRadius;
        public float MvSliderPyramidCapWidth => _mvSglSlidersLookAndFeel[0].CapLookAndFeel.PyramidWidth;
        public float MvSliderPyramidCapHeight => _mvSglSlidersLookAndFeel[0].CapLookAndFeel.PyramidHeight;
        public float MvSliderPyramidCapDepth => _mvSglSlidersLookAndFeel[0].CapLookAndFeel.PyramidDepth;
        public float MvSliderTriPrismCapWidth => _mvSglSlidersLookAndFeel[0].CapLookAndFeel.TrPrismWidth;
        public float MvSliderTriPrismCapHeight => _mvSglSlidersLookAndFeel[0].CapLookAndFeel.TrPrismHeight;
        public float MvSliderTriPrismCapDepth => _mvSglSlidersLookAndFeel[0].CapLookAndFeel.TrPrismDepth;
        public float MvSliderSphereCapRadius => _mvSglSlidersLookAndFeel[0].CapLookAndFeel.SphereRadius;
        public GizmoFillMode3D MvSliderFillMode => _mvSglSlidersLookAndFeel[0].FillMode;
        public GizmoFillMode3D MvSliderCapFillMode => _mvSglSlidersLookAndFeel[0].CapLookAndFeel.FillMode;
        public GizmoCap3DType MvSliderCapType => _mvSglSlidersLookAndFeel[0].CapLookAndFeel.CapType;
        public GizmoShadeMode MvSliderShadeMode => _mvSglSlidersLookAndFeel[0].ShadeMode;
        public GizmoShadeMode MvSliderCapShadeMode => _mvSglSlidersLookAndFeel[0].CapLookAndFeel.ShadeMode;
        public GizmoLine3DType MvSliderLineType => _mvSglSlidersLookAndFeel[0].LineType;
        public Color MvPXColor { get => default; }
        public Color MvNXColor { get => default; }
        public Color MvPYColor { get => default; }
        public Color MvNYColor { get => default; }
        public Color MvPZColor { get => default; }
        public Color MvNZColor { get => default; }
        public float MvDblSliderSize => _mvDblSlidersLookAndFeel[0].QuadWidth;
        public float MvDblSliderBorderBoxHeight => _mvDblSlidersLookAndFeel[0].BorderBoxHeight;
        public float MvDblSliderBorderBoxDepth => _mvDblSlidersLookAndFeel[0].BorderBoxDepth;
        public float MvDblSliderFillAlpha { get => default; }
        public GizmoShadeMode MvDblSliderBorderShadeMode => _mvDblSlidersLookAndFeel[0].BorderShadeMode;
        public GizmoQuad3DBorderType MvDblSliderBorderType => _mvDblSlidersLookAndFeel[0].QuadBorderType;
        public GizmoFillMode3D MvDblSliderBorderFillMode => _mvDblSlidersLookAndFeel[0].BorderFillMode;
        public float MvVertSnapCapQuadWidth => _mvVertSnapCapLookAndFeel.QuadWidth;
        public float MvVertSnapCapQuadHeight => _mvVertSnapCapLookAndFeel.QuadHeight;
        public float MvVertSnapCapCircleRadius => _mvVertSnapCapLookAndFeel.CircleRadius;
        public Color MvVertSnapCapColor { get => default; }
        public Color MvVertSnapCapBorderColor { get => default; }
        public Color MvVertSnapCapHoveredColor { get => default; }
        public Color MvVertSnapCapHoveredBorderColor { get => default; }
        public GizmoFillMode2D MvVertSnapCapFillMode => _mvVertSnapCapLookAndFeel.FillMode;
        public GizmoCap2DType MvVertSnapCapType => _mvVertSnapCapLookAndFeel.CapType;
        public Color MvHoveredColor { get => default; }
        public float RtScale => _rtMidCapLookAndFeel.Scale;
        public float RtRadius => _rtMidCapLookAndFeel.SphereRadius;
        public bool RtUseZoomFactor => _rtMidCapLookAndFeel.UseZoomFactor;
        public Color RtXBorderColor { get => default; }
        public Color RtYBorderColor { get => default; }
        public Color RtZBorderColor { get => default; }
        public Color RtHoveredColor { get => default; }
        public float RtAxisTorusThickness => _rtAxesLookAndFeel[0].BorderTorusThickness;
        public float RtAxisCylTorusWidth => _rtAxesLookAndFeel[0].BorderCylTorusWidth;
        public float RtAxisCylTorusHeight => _rtAxesLookAndFeel[0].BorderCylTorusHeight;
        public float RtAxisCullAlphaScale => _rtAxesLookAndFeel[0].BorderCircleCullAlphaScale;
        public GizmoShadeMode RtShadeMode => _rtMidCapLookAndFeel.ShadeMode;
        public GizmoCircle3DBorderType RtAxisBorderType => _rtAxesLookAndFeel[0].CircleBorderType;
        public GizmoFillMode3D RtAxisBorderFillMode => _rtAxesLookAndFeel[0].BorderFillMode;
        public int RtNumAxisTorusWireAxialSlices => _rtAxesLookAndFeel[0].NumBorderTorusWireAxialSlices;
        public Color RtRotationArcColor { get => default; }
        public Color RtRotationArcBorderColor { get => default; }
        public bool RtUseShortestRotationArc => _rtAxesLookAndFeel[0].RotationArcLookAndFeel.UseShortestRotation;
        public bool IsRtRotationArcVisible => _rtAxesLookAndFeel[0].IsRotationArcVisible;
        public Color RtMidCapColor { get => default; }
        public Color RtHoveredMidCapColor { get => default; }
        public bool IsRtMidCapVisible => _isRtMidCapVisible;
        public bool IsRtMidCapBorderVisible => _rtMidCapLookAndFeel.IsSphereBorderVisible;
        public float RtCamLookSliderRadiusOffset { get => default; }
        public Color RtCamLookSliderBorderColor { get => default; }
        public Color RtCamLookSliderHoveredBorderColor { get => default; }
        public GizmoPolygon2DBorderType RtCamLookSliderPolyBorderType => _rtCamLookSliderLookAndFeel.PolygonBorderType;
        public float RtCamLookSliderPolyBorderThickness => _rtCamLookSliderLookAndFeel.BorderPolyThickness;
        public bool IsRtCamLookSliderVisible => _isRtCamLookSliderVisible;
        public float ScScale => _scMidCapLookAndFeel.Scale;
        public bool ScUseZoomFactor => _scMidCapLookAndFeel.UseZoomFactor;
        public float ScSliderLength => _scSglSlidersLookAndFeel[0].Length;
        public float ScBoxSliderHeight => _scSglSlidersLookAndFeel[0].BoxHeight;
        public float ScBoxSliderDepth => _scSglSlidersLookAndFeel[0].BoxDepth;
        public float ScCylinderSliderRadius => _scSglSlidersLookAndFeel[0].CylinderRadius;
        public float ScSliderBoxCapWidth => _scSglSlidersLookAndFeel[0].CapLookAndFeel.BoxWidth;
        public float ScSliderBoxCapHeight => _scSglSlidersLookAndFeel[0].CapLookAndFeel.BoxHeight;
        public float ScSliderBoxCapDepth => _scSglSlidersLookAndFeel[0].CapLookAndFeel.BoxDepth;
        public float ScSliderConeCapHeight => _scSglSlidersLookAndFeel[0].CapLookAndFeel.ConeHeight;
        public float ScSliderConeCapBaseRadius => _scSglSlidersLookAndFeel[0].CapLookAndFeel.ConeRadius;
        public float ScSliderPyramidCapWidth => _scSglSlidersLookAndFeel[0].CapLookAndFeel.PyramidWidth;
        public float ScSliderPyramidCapHeight => _scSglSlidersLookAndFeel[0].CapLookAndFeel.PyramidHeight;
        public float ScSliderPyramidCapDepth => _scSglSlidersLookAndFeel[0].CapLookAndFeel.PyramidDepth;
        public float ScSliderTriPrismCapWidth => _scSglSlidersLookAndFeel[0].CapLookAndFeel.TrPrismWidth;
        public float ScSliderTriPrismCapHeight => _scSglSlidersLookAndFeel[0].CapLookAndFeel.TrPrismHeight;
        public float ScSliderTriPrismCapDepth => _scSglSlidersLookAndFeel[0].CapLookAndFeel.TrPrismDepth;
        public float ScSliderSphereCapRadius => _scSglSlidersLookAndFeel[0].CapLookAndFeel.SphereRadius;
        public GizmoFillMode3D ScSliderFillMode => _scSglSlidersLookAndFeel[0].FillMode;
        public GizmoFillMode3D ScSliderCapFillMode => _scSglSlidersLookAndFeel[0].CapLookAndFeel.FillMode;
        public GizmoCap3DType ScSliderCapType => _scSglSlidersLookAndFeel[0].CapLookAndFeel.CapType;
        public GizmoShadeMode ScSliderShadeMode => _scSglSlidersLookAndFeel[0].ShadeMode;
        public GizmoShadeMode ScSliderCapShadeMode => _scSglSlidersLookAndFeel[0].CapLookAndFeel.ShadeMode;
        public GizmoLine3DType ScSliderLineType => _scSglSlidersLookAndFeel[0].LineType;
        public Color ScPXColor { get => default; }
        public Color ScNXColor { get => default; }
        public Color ScPYColor { get => default; }
        public Color ScNYColor { get => default; }
        public Color ScPZColor { get => default; }
        public Color ScNZColor { get => default; }
        public float ScDblSliderSize => _scDblSlidersLookAndFeel[0].RATriangleXLength;
        public float ScDblSliderFillAlpha { get => default; }
        public float ScMidCapBoxWidth => _scMidCapLookAndFeel.BoxWidth;
        public float ScMidCapBoxHeight => _scMidCapLookAndFeel.BoxHeight;
        public float ScMidCapBoxDepth => _scMidCapLookAndFeel.BoxDepth;
        public float ScMidCapSphereRadius => _scMidCapLookAndFeel.SphereRadius;
        public GizmoCap3DType ScMidCapType => _scMidCapLookAndFeel.CapType;
        public GizmoShadeMode ScMidCapShadeMode => _scMidCapLookAndFeel.ShadeMode;
        public GizmoFillMode3D ScMidCapFillMode => _scMidCapLookAndFeel.FillMode;
        public bool IsScMidCapVisible => _isScMidCapVisible;
        public Color ScMidCapColor { get => default; }
        public Color ScHoveredColor { get => default; }
        public bool IsScScaleGuideVisible => _isScScaleGuideVisible;
        public float ScScaleGuideAxisLength => _scScaleGuideLookAndFeel.AxisLength;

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

        public UniversalGizmoLookAndFeel3D() { }

        public bool IsMvVertSnapCapTypeAllowed(GizmoCap2DType capType) { return default; }
        public List<Enum> GetAllowedMvVertSnapCapTypes() { return default; }
        public void SetMvVertSnapCapType(GizmoCap2DType capType) { }
        public void SetMvVertSnapCapQuadWidth(float width) { }
        public void SetMvVertSnapCapQuadHeight(float height) { }

        public void SetMvVertSnapCapCircleRadius(float radius)
        {
            _mvVertSnapCapLookAndFeel.CircleRadius = radius;
        }

        public void SetMvVertSnapCapFillMode(GizmoFillMode2D fillMode)
        {
            _mvVertSnapCapLookAndFeel.FillMode = fillMode;
        }

        public void SetMvVertSnapCapColor(Color color) { }
        public void SetMvVertSnapCapBorderColor(Color color) { }
        public void SetMvVertSnapCapHoveredColor(Color color) { }
        public void SetMvVertSnapCapHoveredBorderColor(Color color) { }
        public bool IsMvSliderVisible(int axisIndex, AxisSign axisSign) { return default; }
        public bool IsMvDblSliderVisible(PlaneId planeId) { return default; }
        public bool IsMvSliderCapVisible(int axisIndex, AxisSign axisSign) { return default; }
        public bool IsMvPositiveSliderVisible(int axisIndex) { return default; }
        public bool IsMvPositiveSliderCapVisible(int axisIndex) { return default; }
        public bool IsMvNegativeSliderVisible(int axisIndex) { return default; }
        public bool IsMvNegativeSliderCapVisible(int axisIndex) { return default; }
        public void SetMvSliderVisible(int axisIndex, AxisSign axisSign, bool isVisible) { }
        public void SetMvDblSliderVisible(PlaneId planeId, bool isVisible) { }
        public void SetMvSliderCapVisible(int axisIndex, AxisSign axisSign, bool isVisible) { }
        public void SetMvPositiveSliderVisible(int axisIndex, bool isVisible) { }
        public void SetMvPositiveSliderCapVisible(int axisIndex, bool isVisible) { }
        public void SetMvNegativeSliderVisible(int axisIndex, bool isVisible) { }
        public void SetMvNegativeSliderCapVisible(int axisIndex, bool isVisible) { }
        public void SetMvSliderLength(float axisLength) { }
        public void SetMvSliderLineType(GizmoLine3DType lineType) { }
        public void SetMvDblSliderBorderType(GizmoQuad3DBorderType borderType) { }
        public void SetMvDblSliderBorderBoxHeight(float height) { }
        public void SetMvDblSliderBorderBoxDepth(float depth) { }
        public void SetMvBoxSliderHeight(float height) { }
        public void SetMvBoxSliderDepth(float depth) { }
        public void SetMvCylinderSliderRadius(float radius) { }
        public void SetMvDblSliderSize(float size) { }
        public void SetMvScale(float scale) { }
        public void SetMvUseZoomFactor(bool useZoomFactor) { }
        public void SetMvAxisColor(int axisIndex, Color color) { }
        public void SetMvDblSliderFillAlpha(float alpha) { }
        public void SetMvHoveredColor(Color hoveredColor) { }
        public void SetMvSliderShadeMode(GizmoShadeMode shadeMode) { }
        public void SetMvSliderCapShadeMode(GizmoShadeMode shadeMode) { }
        public void SetMvDblSliderBorderShadeMode(GizmoShadeMode shadeMode) { }
        public void SetMvSliderCapType(GizmoCap3DType capType) { }
        public void SetMvSliderFillMode(GizmoFillMode3D fillMode) { }
        public void SetMvSliderCapFillMode(GizmoFillMode3D fillMode) { }
        public void SetMvDblSliderBorderFillMode(GizmoFillMode3D fillMode) { }
        public void SetMvSliderBoxCapWidth(float width) { }
        public void SetMvSliderBoxCapHeight(float height) { }
        public void SetMvSliderBoxCapDepth(float depth) { }
        public void SetMvSliderConeCapHeight(float height) { }
        public void SetMvSliderConeCapBaseRadius(float radius) { }
        public void SetMvSliderPyramidCapWidth(float width) { }
        public void SetMvSliderPyramidCapHeight(float height) { }
        public void SetMvSliderPyramidCapDepth(float depth) { }
        public void SetMvSliderTriPrismCapWidth(float width) { }
        public void SetMvSliderTriPrismCapHeight(float height) { }
        public void SetMvSliderTriPrismCapDepth(float depth) { }
        public void SetMvSliderSphereCapRadius(float radius) { }
        public void ConnectMvSliderLookAndFeel(GizmoLineSlider3D slider, int axisIndex, AxisSign axisSign) { }
        public void ConnectMvDblSliderLookAndFeel(GizmoPlaneSlider3D dblSlider, PlaneId planeId) { }

        public void ConnectMvVertSnapCapLookAndFeel(GizmoCap2D vertSnapCap)
        {
            vertSnapCap.SharedLookAndFeel = _mvVertSnapCapLookAndFeel;
        }

        public void Inherit(MoveGizmoLookAndFeel3D lookAndFeel) { }
        private GizmoLineSlider3DLookAndFeel GetMvSglSliderLookAndFeel(int axisIndex, AxisSign axisSign) { return default; }
        private GizmoPlaneSlider3DLookAndFeel GetMvDblSliderLookAndFeel(PlaneId planeId) { return default; }
        public bool IsRtAxisVisible(int axisIndex) { return default; }
        public void SetRtAxisVisible(int axisIndex, bool isVisible) { }
        public void SetRtShadeMode(GizmoShadeMode shadeMode) { }
        public void SetRtAxisBorderFillMode(GizmoFillMode3D fillMode) { }
        public void SetRtNumAxisTorusWireAxialSlices(int numSlices) { }
        public void SetRtUseZoomFactor(bool useZoomFactor) { }
        public void SetRtScale(float scale) { }
        public void SetRtRadius(float radius) { }
        public void SetRtAxisBorderCullAlphaScale(float scale) { }
        public void SetRtAxisBorderType(GizmoCircle3DBorderType borderType) { }
        public void SetRtAxisTorusThickness(float thickness) { }
        public void SetRtAxisCylTorusWidth(float width) { }
        public void SetRtAxisCylTorusHeight(float height) { }

        public void SetRtMidCapVisible(bool isVisible)
        {
            _isRtMidCapVisible = isVisible;
        }

        public void SetRtMidCapColor(Color color) { }
        public void SetRtHoveredMidCapColor(Color color) { }

        public void SetRtMidCapBorderVisible(bool isVisible)
        {
            _rtMidCapLookAndFeel.IsSphereBorderVisible = isVisible;
        }

        public void SetRtMidCapBorderColor(Color color) { }
        public void SetRtAxisBorderColor(int axisIndex, Color color) { }
        public void SetRtHoveredColor(Color hoveredColor) { }
        public void SetRtRotationArcColor(Color color) { }
        public void SetRtRotationArcBorderColor(Color color) { }
        public void SetRtUseShortestRotationArc(bool useShortest) { }
        public void SetRtRotationArcVisible(bool isVisible) { }
        public void SetRtCamLookSliderRadiusOffset(float offset) { }
        public void SetRtCamLookSliderBorderColor(Color color) { }
        public void SetRtCamLookSliderHoveredBorderColor(Color color) { }

        public void SetRtCamLookSliderVisible(bool isVisible)
        {
            _isRtCamLookSliderVisible = isVisible;
        }

        public void SetRtCamLookSliderPolyBorderType(GizmoPolygon2DBorderType polyBorderType)
        {
            _rtCamLookSliderLookAndFeel.PolygonBorderType = polyBorderType;
        }

        public void SetRtCamLookSliderPolyBorderThickness(float thickness) { }
        public void ConnectRtSliderLookAndFeel(GizmoPlaneSlider3D slider, int axisIndex) { }

        public void ConnectRtMidCapLookAndFeel(GizmoCap3D cap)
        {
            cap.SharedLookAndFeel = _rtMidCapLookAndFeel;
        }

        public void ConnectRtCamLookSliderLookAndFeel(GizmoPlaneSlider2D slider)
        {
            slider.SharedLookAndFeel = _rtCamLookSliderLookAndFeel;
        }

        public void Inherit(RotationGizmoLookAndFeel3D lookAndFeel) { }

        public void SetScScaleGuideVisible(bool isVisible)
        {
            _isScScaleGuideVisible = isVisible;
        }

        public bool IsScDblSliderVisible(PlaneId planeId) { return default; }
        public void SetScDblSliderVisible(PlaneId planeId, bool isVisible) { }
        public bool IsScSliderVisible(int axisIndex, AxisSign axisSign) { return default; }
        public bool IsScSliderCapVisible(int axisIndex, AxisSign axisSign) { return default; }
        public bool IsScPositiveSliderVisible(int axisIndex) { return default; }
        public bool IsScPositiveSliderCapVisible(int axisIndex) { return default; }
        public bool IsScNegativeSliderVisible(int axisIndex) { return default; }
        public bool IsScNegativeSliderCapVisible(int axisIndex) { return default; }
        public void SetScSliderVisible(int axisIndex, AxisSign axisSign, bool isVisible) { }
        public void SetScSliderCapVisible(int axisIndex, AxisSign axisSign, bool isVisible) { }
        public void SetScPositiveSliderVisible(int axisIndex, bool isVisible) { }
        public void SetScPositiveSliderCapVisible(int axisIndex, bool isVisible) { }
        public void SetScNegativeSliderVisible(int axisIndex, bool isVisible) { }
        public void SetScNegativeSliderCapVisible(int axisIndex, bool isVisible) { }
        public void SetScSliderLength(float axisLength) { }
        public void SetScSliderLineType(GizmoLine3DType lineType) { }
        public void SetScBoxSliderHeight(float height) { }
        public void SetScBoxSliderDepth(float depth) { }
        public void SetScCylinderSliderRadius(float radius) { }
        public void SetScScale(float scale) { }
        public void SetScUseZoomFactor(bool useZoomFactor) { }
        public void SetScScaleGuideAxisLength(float length) { }
        public void SetScAxisColor(int axisIndex, Color color) { }
        public void SetScDblSliderFillAlpha(float alpha) { }
        public void SetScMidCapColor(Color color) { }

        public void SetScMidCapVisible(bool visible)
        {
            _isScMidCapVisible = visible;
        }

        public void SetScHoveredColor(Color hoveredColor) { }
        public void SetScSliderShadeMode(GizmoShadeMode shadeMode) { }
        public void SetScSliderCapShadeMode(GizmoShadeMode shadeMode) { }

        public void SetScMidCapShadeMode(GizmoShadeMode shadeMode)
        {
            _scMidCapLookAndFeel.ShadeMode = shadeMode;
        }

        public void SetScSliderCapType(GizmoCap3DType capType) { }
        public void SetScMidCapType(GizmoCap3DType capType) { }
        public bool IsScMidCapTypeAllowed(GizmoCap3DType capType) { return default; }
        public List<Enum> GetAllowedScMidCapTypes() { return default; }
        public void SetScSliderFillMode(GizmoFillMode3D fillMode) { }
        public void SetScSliderCapFillMode(GizmoFillMode3D fillMode) { }

        public void SetScMidCapFillMode(GizmoFillMode3D fillMode)
        {
            _scMidCapLookAndFeel.FillMode = fillMode;
        }

        public void SetScSliderBoxCapWidth(float width) { }
        public void SetScSliderBoxCapHeight(float height) { }
        public void SetScSliderBoxCapDepth(float depth) { }
        public void SetScSliderConeCapHeight(float height) { }
        public void SetScSliderConeCapBaseRadius(float radius) { }
        public void SetScSliderPyramidCapWidth(float width) { }
        public void SetScSliderPyramidCapHeight(float height) { }
        public void SetScSliderPyramidCapDepth(float depth) { }
        public void SetScSliderTriPrismCapWidth(float width) { }
        public void SetScSliderTriPrismCapHeight(float height) { }
        public void SetScSliderTriPrismCapDepth(float depth) { }
        public void SetScSliderSphereCapRadius(float radius) { }
        public void SetScMidCapBoxWidth(float width) { }
        public void SetScMidCapBoxHeight(float height) { }
        public void SetScMidCapBoxDepth(float depth) { }
        public void SetScMidCapSphereRadius(float radius) { }
        public void SetScDblSliderSize(float size) { }
        public void ConnectScSliderLookAndFeel(GizmoLineSlider3D slider, int axisIndex, AxisSign axisSign) { }

        public void ConnectScMidCapLookAndFeel(GizmoCap3D cap)
        {
            cap.SharedLookAndFeel = _scMidCapLookAndFeel;
        }

        public void ConnectScDblSliderLookAndFeel(GizmoPlaneSlider3D slider, PlaneId planeId) { }

        public void ConnectScGizmoScaleGuideLookAndFeel(GizmoScaleGuide scaleGuide)
        {
            scaleGuide.SharedLookAndFeel = _scScaleGuideLookAndFeel;
        }

        public void Inherit(ScaleGizmoLookAndFeel3D lookAndFeel) { }
        private GizmoLineSlider3DLookAndFeel GetScSglSliderLookAndFeel(int axisIndex, AxisSign axisSign) { return default; }
        private GizmoPlaneSlider3DLookAndFeel GetScDblSliderLookAndFeel(PlaneId planeId) { return default; }
    }
}
