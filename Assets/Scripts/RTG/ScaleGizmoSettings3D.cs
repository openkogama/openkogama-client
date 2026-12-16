using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class ScaleGizmoSettings3D : Settings
    {
        [SerializeField]
        private float _uniformSnapStep = 0.1f;
        [SerializeField]
        private GizmoLineSlider3DSettings[] _sglSliderSettings = new GizmoLineSlider3DSettings[6];
        [SerializeField]
        private GizmoPlaneSlider3DSettings[] _dblSliderSettings = new GizmoPlaneSlider3DSettings[3];

        public float LineSliderHoverEps => _sglSliderSettings[0].LineHoverEps;
        public float BoxSliderHoverEps => _sglSliderSettings[0].BoxHoverEps;
        public float CylinderSliderHoverEps => _sglSliderSettings[0].CylinderHoverEps;
        public float XSnapStep => _sglSliderSettings[0].ScaleSnapStep;
        public float YSnapStep => _sglSliderSettings[1].ScaleSnapStep;
        public float ZSnapStep => _sglSliderSettings[2].ScaleSnapStep;
        public float XYSnapStep => _dblSliderSettings[0].ProportionalScaleSnapStep;
        public float YZSnapStep => _dblSliderSettings[1].ProportionalScaleSnapStep;
        public float ZXSnapStep => _dblSliderSettings[2].ProportionalScaleSnapStep;
        public float UniformSnapStep => _uniformSnapStep;
        public float DragSensitivity => _sglSliderSettings[0].ScaleSensitivity;

        public ScaleGizmoSettings3D() { }

        public void SetLineSliderHoverEps(float eps) { }
        public void SetBoxSliderHoverEps(float eps) { }
        public void SetCylinderSliderHoverEps(float eps) { }
        public void SetXSnapStep(float snapStep) { }
        public void SetYSnapStep(float snapStep) { }
        public void SetZSnapStep(float snapStep) { }
        public void SetXYSnapStep(float snapStep) { }
        public void SetYZSnapStep(float snapStep) { }
        public void SetZXSnapStep(float snapStep) { }
        public void SetUniformScaleSnapStep(float snapStep) { }
        public void SetDragSensitivity(float sensitivity) { }
        public void ConnectSliderSettings(GizmoLineSlider3D slider, int axisIndex, AxisSign axisSign) { }
        public void ConnectDblSliderSettings(GizmoPlaneSlider3D dblSlider, PlaneId planeId) { }
        private GizmoLineSlider3DSettings GetSglSliderSettings(int axisIndex, AxisSign axisSign) { return default; }
        private GizmoPlaneSlider3DSettings GetDblSliderSettings(PlaneId planeId) { return default; }
    }
}
