using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class RotationGizmoSettings3D : Settings
    {
        [SerializeField]
        private float _camRightSnapStep;
        [SerializeField]
        private float _camUpSnapStep;
        [SerializeField]
        private GizmoPlaneSlider3DSettings[] _sliderSettings;
        [SerializeField]
        private GizmoPlaneSlider2DSettings _camLookSliderSettings;

        public float AxisLineHoverEps { get => default; }
        public float AxisTorusHoverEps { get => default; }
        public float CamLookLineHoverEps { get => default; }
        public float CamLookThickHoverEps { get => default; }
        public bool CanHoverCulledPixels { get => default; }
        public GizmoSnapMode SnapMode { get => default; }
        public float XSnapStep { get => default; }
        public float YSnapStep { get => default; }
        public float ZSnapStep { get => default; }
        public float CamRightSnapStep { get => default; }
        public float CamUpSnapStep { get => default; }
        public float CamLookSnapStep { get => default; }
        public float DragSensitivity { get => default; }

        public RotationGizmoSettings3D() { }

        public void SetCanHoverCulledPixels(bool canHover) { }
        public void SetAxisLineHoverEps(float eps) { }
        public void SetAxisTorusHoverEps(float eps) { }
        public void SetCamLookLineHoverEps(float eps) { }
        public void SetCamLookThickHoverEps(float eps) { }
        public void SetAxisSnapStep(int axisIndex, float snapStep) { }
        public void SetCamRightSnapStep(float snapStep) { }
        public void SetCamUpSnapStep(float snapStep) { }
        public void SetCamLookSnapStep(float snapStep) { }
        public void SetSnapMode(GizmoSnapMode snapMode) { }
        public void SetDragSensitivity(float sensitivity) { }
        public void ConnectSliderSettings(GizmoPlaneSlider3D slider, int axisIndex) { }
        public void ConnectCamLookSliderSettings(GizmoPlaneSlider2D slider) { }
    }
}
