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
        private GizmoCap2DLookAndFeel _mvVertSnapCapLookAndFeel;
        [SerializeField]
        private bool[] _mvSglSliderVis;
        [SerializeField]
        private bool[] _mvSglSliderCapVis;
        [SerializeField]
        private bool[] _mvDblSliderVis;
        [SerializeField]
        private GizmoLineSlider3DLookAndFeel[] _mvSglSlidersLookAndFeel;
        [SerializeField]
        private GizmoPlaneSlider3DLookAndFeel[] _mvDblSlidersLookAndFeel;
        [SerializeField]
        private bool _isRtMidCapVisible;
        [SerializeField]
        private GizmoCap3DLookAndFeel _rtMidCapLookAndFeel;
        [SerializeField]
        private bool[] _rtAxesVis;
        [SerializeField]
        private GizmoPlaneSlider3DLookAndFeel[] _rtAxesLookAndFeel;
        [SerializeField]
        private bool _isRtCamLookSliderVisible;
        [SerializeField]
        private float _rtCamLookSliderRadiusOffset;
        [SerializeField]
        private GizmoPlaneSlider2DLookAndFeel _rtCamLookSliderLookAndFeel;
        [SerializeField]
        private GizmoCap3DLookAndFeel _scMidCapLookAndFeel;
        [SerializeField]
        private bool[] _scSglSliderVis;
        [SerializeField]
        private bool[] _scSglSliderCapVis;
        [SerializeField]
        private bool[] _scDblSliderVis;
        [SerializeField]
        private bool _isScMidCapVisible;
        [SerializeField]
        private GizmoScaleGuideLookAndFeel _scScaleGuideLookAndFeel;
        [SerializeField]
        private bool _isScScaleGuideVisible;
        [SerializeField]
        private GizmoLineSlider3DLookAndFeel[] _scSglSlidersLookAndFeel;
        [SerializeField]
        private GizmoPlaneSlider3DLookAndFeel[] _scDblSlidersLookAndFeel;

        public float MvScale { get => default; }
        public bool MvUseZoomFactor { get => default; }
        public float MvSliderLength { get => default; }
        public float MvBoxSliderHeight { get => default; }
        public float MvBoxSliderDepth { get => default; }
        public float MvCylinderSliderRadius { get => default; }
        public float MvSliderBoxCapWidth { get => default; }
        public float MvSliderBoxCapHeight { get => default; }
        public float MvSliderBoxCapDepth { get => default; }
        public float MvSliderConeCapHeight { get => default; }
        public float MvSliderConeCapBaseRadius { get => default; }
        public float MvSliderPyramidCapWidth { get => default; }
        public float MvSliderPyramidCapHeight { get => default; }
        public float MvSliderPyramidCapDepth { get => default; }
        public float MvSliderTriPrismCapWidth { get => default; }
        public float MvSliderTriPrismCapHeight { get => default; }
        public float MvSliderTriPrismCapDepth { get => default; }
        public float MvSliderSphereCapRadius { get => default; }
        public GizmoFillMode3D MvSliderFillMode { get => default; }
        public GizmoFillMode3D MvSliderCapFillMode { get => default; }
        public GizmoCap3DType MvSliderCapType { get => default; }
        public GizmoShadeMode MvSliderShadeMode { get => default; }
        public GizmoShadeMode MvSliderCapShadeMode { get => default; }
        public GizmoLine3DType MvSliderLineType { get => default; }
        public Color MvPXColor { get => default; }
        public Color MvNXColor { get => default; }
        public Color MvPYColor { get => default; }
        public Color MvNYColor { get => default; }
        public Color MvPZColor { get => default; }
        public Color MvNZColor { get => default; }
        public float MvDblSliderSize { get => default; }
        public float MvDblSliderBorderBoxHeight { get => default; }
        public float MvDblSliderBorderBoxDepth { get => default; }
        public float MvDblSliderFillAlpha { get => default; }
        public GizmoShadeMode MvDblSliderBorderShadeMode { get => default; }
        public GizmoQuad3DBorderType MvDblSliderBorderType { get => default; }
        public GizmoFillMode3D MvDblSliderBorderFillMode { get => default; }
        public float MvVertSnapCapQuadWidth { get => default; }
        public float MvVertSnapCapQuadHeight { get => default; }
        public float MvVertSnapCapCircleRadius { get => default; }
        public Color MvVertSnapCapColor { get => default; }
        public Color MvVertSnapCapBorderColor { get => default; }
        public Color MvVertSnapCapHoveredColor { get => default; }
        public Color MvVertSnapCapHoveredBorderColor { get => default; }
        public GizmoFillMode2D MvVertSnapCapFillMode { get => default; }
        public GizmoCap2DType MvVertSnapCapType { get => default; }
        public Color MvHoveredColor { get => default; }
        public float RtScale { get => default; }
        public float RtRadius { get => default; }
        public bool RtUseZoomFactor { get => default; }
        public Color RtXBorderColor { get => default; }
        public Color RtYBorderColor { get => default; }
        public Color RtZBorderColor { get => default; }
        public Color RtHoveredColor { get => default; }
        public float RtAxisTorusThickness { get => default; }
        public float RtAxisCylTorusWidth { get => default; }
        public float RtAxisCylTorusHeight { get => default; }
        public float RtAxisCullAlphaScale { get => default; }
        public GizmoShadeMode RtShadeMode { get => default; }
        public GizmoCircle3DBorderType RtAxisBorderType { get => default; }
        public GizmoFillMode3D RtAxisBorderFillMode { get => default; }
        public int RtNumAxisTorusWireAxialSlices { get => default; }
        public Color RtRotationArcColor { get => default; }
        public Color RtRotationArcBorderColor { get => default; }
        public bool RtUseShortestRotationArc { get => default; }
        public bool IsRtRotationArcVisible { get => default; }
        public Color RtMidCapColor { get => default; }
        public Color RtHoveredMidCapColor { get => default; }
        public bool IsRtMidCapVisible { get => default; }
        public bool IsRtMidCapBorderVisible { get => default; }
        public float RtCamLookSliderRadiusOffset { get => default; }
        public Color RtCamLookSliderBorderColor { get => default; }
        public Color RtCamLookSliderHoveredBorderColor { get => default; }
        public GizmoPolygon2DBorderType RtCamLookSliderPolyBorderType { get => default; }
        public float RtCamLookSliderPolyBorderThickness { get => default; }
        public bool IsRtCamLookSliderVisible { get => default; }
        public float ScScale { get => default; }
        public bool ScUseZoomFactor { get => default; }
        public float ScSliderLength { get => default; }
        public float ScBoxSliderHeight { get => default; }
        public float ScBoxSliderDepth { get => default; }
        public float ScCylinderSliderRadius { get => default; }
        public float ScSliderBoxCapWidth { get => default; }
        public float ScSliderBoxCapHeight { get => default; }
        public float ScSliderBoxCapDepth { get => default; }
        public float ScSliderConeCapHeight { get => default; }
        public float ScSliderConeCapBaseRadius { get => default; }
        public float ScSliderPyramidCapWidth { get => default; }
        public float ScSliderPyramidCapHeight { get => default; }
        public float ScSliderPyramidCapDepth { get => default; }
        public float ScSliderTriPrismCapWidth { get => default; }
        public float ScSliderTriPrismCapHeight { get => default; }
        public float ScSliderTriPrismCapDepth { get => default; }
        public float ScSliderSphereCapRadius { get => default; }
        public GizmoFillMode3D ScSliderFillMode { get => default; }
        public GizmoFillMode3D ScSliderCapFillMode { get => default; }
        public GizmoCap3DType ScSliderCapType { get => default; }
        public GizmoShadeMode ScSliderShadeMode { get => default; }
        public GizmoShadeMode ScSliderCapShadeMode { get => default; }
        public GizmoLine3DType ScSliderLineType { get => default; }
        public Color ScPXColor { get => default; }
        public Color ScNXColor { get => default; }
        public Color ScPYColor { get => default; }
        public Color ScNYColor { get => default; }
        public Color ScPZColor { get => default; }
        public Color ScNZColor { get => default; }
        public float ScDblSliderSize { get => default; }
        public float ScDblSliderFillAlpha { get => default; }
        public float ScMidCapBoxWidth { get => default; }
        public float ScMidCapBoxHeight { get => default; }
        public float ScMidCapBoxDepth { get => default; }
        public float ScMidCapSphereRadius { get => default; }
        public GizmoCap3DType ScMidCapType { get => default; }
        public GizmoShadeMode ScMidCapShadeMode { get => default; }
        public GizmoFillMode3D ScMidCapFillMode { get => default; }
        public bool IsScMidCapVisible { get => default; }
        public Color ScMidCapColor { get => default; }
        public Color ScHoveredColor { get => default; }
        public bool IsScScaleGuideVisible { get => default; }
        public float ScScaleGuideAxisLength { get => default; }
        public UniversalGizmoSettingsCategory DisplayCategory { get => default; set { } }

        public UniversalGizmoLookAndFeel3D() { }

        public bool IsMvVertSnapCapTypeAllowed(GizmoCap2DType capType) { return default; }
        public List<Enum> GetAllowedMvVertSnapCapTypes() { return default; }
        public void SetMvVertSnapCapType(GizmoCap2DType capType) { }
        public void SetMvVertSnapCapQuadWidth(float width) { }
        public void SetMvVertSnapCapQuadHeight(float height) { }
        public void SetMvVertSnapCapCircleRadius(float radius) { }
        public void SetMvVertSnapCapFillMode(GizmoFillMode2D fillMode) { }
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
        public void ConnectMvVertSnapCapLookAndFeel(GizmoCap2D vertSnapCap) { }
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
        public void SetRtMidCapVisible(bool isVisible) { }
        public void SetRtMidCapColor(Color color) { }
        public void SetRtHoveredMidCapColor(Color color) { }
        public void SetRtMidCapBorderVisible(bool isVisible) { }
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
        public void SetRtCamLookSliderVisible(bool isVisible) { }
        public void SetRtCamLookSliderPolyBorderType(GizmoPolygon2DBorderType polyBorderType) { }
        public void SetRtCamLookSliderPolyBorderThickness(float thickness) { }
        public void ConnectRtSliderLookAndFeel(GizmoPlaneSlider3D slider, int axisIndex) { }
        public void ConnectRtMidCapLookAndFeel(GizmoCap3D cap) { }
        public void ConnectRtCamLookSliderLookAndFeel(GizmoPlaneSlider2D slider) { }
        public void Inherit(RotationGizmoLookAndFeel3D lookAndFeel) { }
        public void SetScScaleGuideVisible(bool isVisible) { }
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
        public void SetScMidCapVisible(bool visible) { }
        public void SetScHoveredColor(Color hoveredColor) { }
        public void SetScSliderShadeMode(GizmoShadeMode shadeMode) { }
        public void SetScSliderCapShadeMode(GizmoShadeMode shadeMode) { }
        public void SetScMidCapShadeMode(GizmoShadeMode shadeMode) { }
        public void SetScSliderCapType(GizmoCap3DType capType) { }
        public void SetScMidCapType(GizmoCap3DType capType) { }
        public bool IsScMidCapTypeAllowed(GizmoCap3DType capType) { return default; }
        public List<Enum> GetAllowedScMidCapTypes() { return default; }
        public void SetScSliderFillMode(GizmoFillMode3D fillMode) { }
        public void SetScSliderCapFillMode(GizmoFillMode3D fillMode) { }
        public void SetScMidCapFillMode(GizmoFillMode3D fillMode) { }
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
        public void ConnectScMidCapLookAndFeel(GizmoCap3D cap) { }
        public void ConnectScDblSliderLookAndFeel(GizmoPlaneSlider3D slider, PlaneId planeId) { }
        public void ConnectScGizmoScaleGuideLookAndFeel(GizmoScaleGuide scaleGuide) { }
        public void Inherit(ScaleGizmoLookAndFeel3D lookAndFeel) { }
        private GizmoLineSlider3DLookAndFeel GetScSglSliderLookAndFeel(int axisIndex, AxisSign axisSign) { return default; }
        private GizmoPlaneSlider3DLookAndFeel GetScDblSliderLookAndFeel(PlaneId planeId) { return default; }
    }
}
