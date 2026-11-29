using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class RotationGizmoLookAndFeel3D : Settings
    {
        [SerializeField]
        private bool _isMidCapVisible;
        [SerializeField]
        private GizmoCap3DLookAndFeel _midCapLookAndFeel;
        [SerializeField]
        private bool[] _axesVis;
        [SerializeField]
        private GizmoPlaneSlider3DLookAndFeel[] _axesLookAndFeel;
        [SerializeField]
        private bool _isCamLookSliderVisible;
        [SerializeField]
        private float _camLookSliderRadiusOffset;
        [SerializeField]
        private GizmoPlaneSlider2DLookAndFeel _camLookSliderLookAndFeel;

        public float Scale { get => default; }
        public float Radius { get => default; }
        public bool UseZoomFactor { get => default; }
        public Color XBorderColor { get => default; }
        public Color YBorderColor { get => default; }
        public Color ZBorderColor { get => default; }
        public Color HoveredColor { get => default; }
        public float AxisTorusThickness { get => default; }
        public float AxisCylTorusWidth { get => default; }
        public float AxisCylTorusHeight { get => default; }
        public float AxisCullAlphaScale { get => default; }
        public GizmoShadeMode ShadeMode { get => default; }
        public GizmoCircle3DBorderType AxisBorderType { get => default; }
        public GizmoFillMode3D AxisBorderFillMode { get => default; }
        public int NumAxisTorusWireAxialSlices { get => default; }
        public Color RotationArcColor { get => default; }
        public Color RotationArcBorderColor { get => default; }
        public bool UseShortestRotationArc { get => default; }
        public bool IsRotationArcVisible { get => default; }
        public Color MidCapColor { get => default; }
        public Color MidCapBorderColor { get => default; }
        public Color HoveredMidCapColor { get => default; }
        public bool IsMidCapVisible { get => default; }
        public bool IsMidCapBorderVisible { get => default; }
        public float CamLookSliderRadiusOffset { get => default; }
        public Color CamLookSliderBorderColor { get => default; }
        public Color CamLookSliderHoveredBorderColor { get => default; }
        public GizmoPolygon2DBorderType CamLookSliderPolyBorderType { get => default; }
        public float CamLookSliderPolyBorderThickness { get => default; }
        public bool IsCamLookSliderVisible { get => default; }

        public RotationGizmoLookAndFeel3D() { }

        public bool IsAxisVisible(int axisIndex) { return default; }
        public void SetAxisVisible(int axisIndex, bool isVisible) { }
        public void SetShadeMode(GizmoShadeMode shadeMode) { }
        public void SetAxisBorderFillMode(GizmoFillMode3D fillMode) { }
        public void SetNumAxisTorusWireAxialSlices(int numSlices) { }
        public void SetUseZoomFactor(bool useZoomFactor) { }
        public void SetScale(float scale) { }
        public void SetRadius(float radius) { }
        public void SetAxisBorderCullAlphaScale(float scale) { }
        public void SetAxisBorderType(GizmoCircle3DBorderType borderType) { }
        public void SetAxisTorusThickness(float thickness) { }
        public void SetAxisCylTorusWidth(float width) { }
        public void SetAxisCylTorusHeight(float height) { }
        public void SetMidCapVisible(bool isVisible) { }
        public void SetMidCapColor(Color color) { }
        public void SetHoveredMidCapColor(Color color) { }
        public void SetMidCapBorderVisible(bool isVisible) { }
        public void SetMidCapBorderColor(Color color) { }
        public void SetAxisBorderColor(int axisIndex, Color color) { }
        public void SetHoveredColor(Color hoveredColor) { }
        public void SetRotationArcColor(Color color) { }
        public void SetRotationArcBorderColor(Color color) { }
        public void SetUseShortestRotationArc(bool useShortest) { }
        public void SetRotationArcVisible(bool isVisible) { }
        public void SetCamLookSliderRadiusOffset(float offset) { }
        public void SetCamLookSliderBorderColor(Color color) { }
        public void SetCamLookSliderHoveredBorderColor(Color color) { }
        public void SetCamLookSliderVisible(bool isVisible) { }
        public void SetCamLookSliderPolyBorderType(GizmoPolygon2DBorderType polyBorderType) { }
        public void SetCamLookSliderPolyBorderThickness(float thickness) { }
        public void ConnectSliderLookAndFeel(GizmoPlaneSlider3D slider, int axisIndex) { }
        public void ConnectMidCapLookAndFeel(GizmoCap3D cap) { }
        public void ConnectCamLookSliderLookAndFeel(GizmoPlaneSlider2D slider) { }
    }
}
