using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class MoveGizmoSettings2D : Settings
    {
        [SerializeField]
        private GizmoPlaneSlider2DSettings _dblSliderSettings = new GizmoPlaneSlider2DSettings();
        [SerializeField]
        private GizmoLineSlider2DSettings[] _sglSliderSettings = new GizmoLineSlider2DSettings[4];

        public float LineSliderHoverEps => _sglSliderSettings[0].LineHoverEps;
        public float BoxSliderHoverEps => _sglSliderSettings[0].BoxHoverEps;
        public float XSnapStep => _dblSliderSettings.OffsetSnapStepRight;
        public float YSnapStep => _dblSliderSettings.OffsetSnapStepUp;
        public float DragSensitivity => _dblSliderSettings.OffsetSensitivity;

        public MoveGizmoSettings2D() { }

        public void SetLineSliderHoverEps(float eps) { }
        public void SetBoxSliderHoverEps(float eps) { }
        public void SetXSnapStep(float snapStep) { }
        public void SetYSnapStep(float snapStep) { }
        public void SetDragSensitivity(float sensitivity) { }
        public void ConnectSliderSettings(GizmoLineSlider2D slider, int axisIndex, AxisSign axisSign) { }

        public void ConnectDblSliderSettings(GizmoPlaneSlider2D slider)
        {
            slider.SharedSettings = _dblSliderSettings;
        }

        private GizmoLineSlider2DSettings GetSliderSettings(int axisIndex, AxisSign axisSign) { return default; }
    }
}
