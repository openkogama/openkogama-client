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
        private GizmoPlaneSlider2DSettings _mvDblSliderSettings = new GizmoPlaneSlider2DSettings();
        [SerializeField]
        private GizmoLineSlider2DSettings[] _mvSglSliderSettings = new GizmoLineSlider2DSettings[4];

        public float MvLineSliderHoverEps => _mvSglSliderSettings[0].LineHoverEps;
        public float MvBoxSliderHoverEps => _mvSglSliderSettings[0].BoxHoverEps;
        public float MvXSnapStep => _mvDblSliderSettings.OffsetSnapStepRight;
        public float MvYSnapStep => _mvDblSliderSettings.OffsetSnapStepUp;
        public float MvDragSensitivity => _mvDblSliderSettings.OffsetSensitivity;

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

        public UniversalGizmoSettings2D() { }

        public void SetMvLineSliderHoverEps(float eps) { }
        public void SetMvBoxSliderHoverEps(float eps) { }
        public void SetMvXSnapStep(float snapStep) { }
        public void SetMvYSnapStep(float snapStep) { }
        public void SetMvDragSensitivity(float sensitivity) { }
        public void ConnectMvSliderSettings(GizmoLineSlider2D slider, int axisIndex, AxisSign axisSign) { }

        public void ConnectMvDblSliderSettings(GizmoPlaneSlider2D slider)
        {
            slider.SharedSettings = _mvDblSliderSettings;
        }

        public void Inherit(MoveGizmoSettings2D settings) { }
        private GizmoLineSlider2DSettings GetMvSliderSettings(int axisIndex, AxisSign axisSign) { return default; }
    }
}
