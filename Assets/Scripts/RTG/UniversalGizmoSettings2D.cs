using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class UniversalGizmoSettings2D : Settings
    {
        [SerializeField]
        private UniversalGizmoSettingsCategory _displayCategory;
        [SerializeField]
        private GizmoPlaneSlider2DSettings _mvDblSliderSettings;
        [SerializeField]
        private GizmoLineSlider2DSettings[] _mvSglSliderSettings;

        public float MvLineSliderHoverEps { get => default; }
        public float MvBoxSliderHoverEps { get => default; }
        public float MvXSnapStep { get => default; }
        public float MvYSnapStep { get => default; }
        public float MvDragSensitivity { get => default; }
        public UniversalGizmoSettingsCategory DisplayCategory { get => default; set { } }

        public UniversalGizmoSettings2D() { }

        public void SetMvLineSliderHoverEps(float eps) { }
        public void SetMvBoxSliderHoverEps(float eps) { }
        public void SetMvXSnapStep(float snapStep) { }
        public void SetMvYSnapStep(float snapStep) { }
        public void SetMvDragSensitivity(float sensitivity) { }
        public void ConnectMvSliderSettings(GizmoLineSlider2D slider, int axisIndex, AxisSign axisSign) { }
        public void ConnectMvDblSliderSettings(GizmoPlaneSlider2D slider) { }
        public void Inherit(MoveGizmoSettings2D settings) { }
        private GizmoLineSlider2DSettings GetMvSliderSettings(int axisIndex, AxisSign axisSign) { return default; }
    }
}
