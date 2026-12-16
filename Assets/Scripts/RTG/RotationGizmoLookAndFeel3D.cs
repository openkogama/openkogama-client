using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class RotationGizmoLookAndFeel3D : Settings
    {
        [SerializeField]
        private bool _isMidCapVisible = true;
        [SerializeField]
        private GizmoCap3DLookAndFeel _midCapLookAndFeel = new GizmoCap3DLookAndFeel();
        [SerializeField]
        private bool[] _axesVis = new bool[3];
        [SerializeField]
        private GizmoPlaneSlider3DLookAndFeel[] _axesLookAndFeel = new GizmoPlaneSlider3DLookAndFeel[3];
        [SerializeField]
        private bool _isCamLookSliderVisible = true;
        [SerializeField]
        private float _camLookSliderRadiusOffset = 0.65f;
        [SerializeField]
        private GizmoPlaneSlider2DLookAndFeel _camLookSliderLookAndFeel = new GizmoPlaneSlider2DLookAndFeel();

        public float Scale => _midCapLookAndFeel.Scale;
        public float Radius => _midCapLookAndFeel.SphereRadius;
        public bool UseZoomFactor => _midCapLookAndFeel.UseZoomFactor;
        public Color XBorderColor { get => default; }
        public Color YBorderColor { get => default; }
        public Color ZBorderColor { get => default; }
        public Color HoveredColor { get => default; }
        public float AxisTorusThickness => _axesLookAndFeel[0].BorderTorusThickness;
        public float AxisCylTorusWidth => _axesLookAndFeel[0].BorderCylTorusWidth;
        public float AxisCylTorusHeight => _axesLookAndFeel[0].BorderCylTorusHeight;
        public float AxisCullAlphaScale => _axesLookAndFeel[0].BorderCircleCullAlphaScale;
        public GizmoShadeMode ShadeMode => _midCapLookAndFeel.ShadeMode;
        public GizmoCircle3DBorderType AxisBorderType => _axesLookAndFeel[0].CircleBorderType;
        public GizmoFillMode3D AxisBorderFillMode => _axesLookAndFeel[0].BorderFillMode;
        public int NumAxisTorusWireAxialSlices => _axesLookAndFeel[0].NumBorderTorusWireAxialSlices;
        public Color RotationArcColor { get => default; }
        public Color RotationArcBorderColor { get => default; }
        public bool UseShortestRotationArc => _axesLookAndFeel[0].RotationArcLookAndFeel.UseShortestRotation;
        public bool IsRotationArcVisible => _axesLookAndFeel[0].IsRotationArcVisible;
        public Color MidCapColor { get => default; }
        public Color MidCapBorderColor { get => default; }
        public Color HoveredMidCapColor { get => default; }
        public bool IsMidCapVisible => _isMidCapVisible;
        public bool IsMidCapBorderVisible => _midCapLookAndFeel.IsSphereBorderVisible;
        public float CamLookSliderRadiusOffset { get => default; }
        public Color CamLookSliderBorderColor { get => default; }
        public Color CamLookSliderHoveredBorderColor { get => default; }
        public GizmoPolygon2DBorderType CamLookSliderPolyBorderType => _camLookSliderLookAndFeel.PolygonBorderType;
        public float CamLookSliderPolyBorderThickness => _camLookSliderLookAndFeel.BorderPolyThickness;
        public bool IsCamLookSliderVisible => _isCamLookSliderVisible;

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

        public void SetMidCapVisible(bool isVisible)
        {
            _isMidCapVisible = isVisible;
        }

        public void SetMidCapColor(Color color) { }
        public void SetHoveredMidCapColor(Color color) { }

        public void SetMidCapBorderVisible(bool isVisible)
        {
            _midCapLookAndFeel.IsSphereBorderVisible = isVisible;
        }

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

        public void SetCamLookSliderVisible(bool isVisible)
        {
            _isCamLookSliderVisible = isVisible;
        }

        public void SetCamLookSliderPolyBorderType(GizmoPolygon2DBorderType polyBorderType)
        {
            _camLookSliderLookAndFeel.PolygonBorderType = polyBorderType;
        }

        public void SetCamLookSliderPolyBorderThickness(float thickness) { }
        public void ConnectSliderLookAndFeel(GizmoPlaneSlider3D slider, int axisIndex) { }

        public void ConnectMidCapLookAndFeel(GizmoCap3D cap)
        {
            cap.SharedLookAndFeel = _midCapLookAndFeel;
        }

        public void ConnectCamLookSliderLookAndFeel(GizmoPlaneSlider2D slider)
        {
            slider.SharedLookAndFeel = _camLookSliderLookAndFeel;
        }
    }
}
