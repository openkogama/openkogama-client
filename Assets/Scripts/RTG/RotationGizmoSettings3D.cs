using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class RotationGizmoSettings3D : Settings
    {
        [SerializeField]
        private float _camRightSnapStep = 15f;
        [SerializeField]
        private float _camUpSnapStep = 15f;
        [SerializeField]
        private GizmoPlaneSlider3DSettings[] _sliderSettings = new GizmoPlaneSlider3DSettings[3];
        [SerializeField]
        private GizmoPlaneSlider2DSettings _camLookSliderSettings = new GizmoPlaneSlider2DSettings();

        public float AxisLineHoverEps => _sliderSettings[0].BorderLineHoverEps;
        public float AxisTorusHoverEps => _sliderSettings[0].BorderTorusHoverEps;
        public float CamLookLineHoverEps => _camLookSliderSettings.BorderLineHoverEps;
        public float CamLookThickHoverEps => _camLookSliderSettings.ThickBorderPolyHoverEps;
        public bool CanHoverCulledPixels { get => default; }
        public GizmoSnapMode SnapMode => _sliderSettings[0].RotationSnapMode;
        public float XSnapStep => _sliderSettings[0].RotationSnapStep;
        public float YSnapStep => _sliderSettings[1].RotationSnapStep;
        public float ZSnapStep => _sliderSettings[2].RotationSnapStep;
        public float CamRightSnapStep => _camRightSnapStep;
        public float CamUpSnapStep => _camUpSnapStep;
        public float CamLookSnapStep => _camLookSliderSettings.RotationSnapStep;
        public float DragSensitivity => _sliderSettings[0].RotationSensitivity;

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

        public void ConnectCamLookSliderSettings(GizmoPlaneSlider2D slider)
        {
            slider.SharedSettings = _camLookSliderSettings;
        }
    }
}
