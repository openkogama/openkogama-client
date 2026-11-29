using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class MoveGizmoSettings2D : Settings
    {
        [SerializeField]
        private GizmoPlaneSlider2DSettings _dblSliderSettings;
        [SerializeField]
        private GizmoLineSlider2DSettings[] _sglSliderSettings;

        public float LineSliderHoverEps { get => default; }
        public float BoxSliderHoverEps { get => default; }
        public float XSnapStep { get => default; }
        public float YSnapStep { get => default; }
        public float DragSensitivity { get => default; }

        public MoveGizmoSettings2D() { }

        public void SetLineSliderHoverEps(float eps) { }
        public void SetBoxSliderHoverEps(float eps) { }
        public void SetXSnapStep(float snapStep) { }
        public void SetYSnapStep(float snapStep) { }
        public void SetDragSensitivity(float sensitivity) { }
        public void ConnectSliderSettings(GizmoLineSlider2D slider, int axisIndex, AxisSign axisSign) { }
        public void ConnectDblSliderSettings(GizmoPlaneSlider2D slider) { }
        private GizmoLineSlider2DSettings GetSliderSettings(int axisIndex, AxisSign axisSign) { return default; }
    }
}
