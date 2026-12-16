using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class UniversalGizmoSettings3D : Settings
    {
        [SerializeField]
        private UniversalGizmoSettingsCategory _displayCategory;
        [SerializeField]
        private GizmoObjectVertexSnapSettings _mvVertexSnapSettings = new GizmoObjectVertexSnapSettings();
        [SerializeField]
        private GizmoLineSlider3DSettings[] _mvSglSliderSettings = new GizmoLineSlider3DSettings[6];
        [SerializeField]
        private GizmoPlaneSlider3DSettings[] _mvDblSliderSettings = new GizmoPlaneSlider3DSettings[3];
        [SerializeField]
        private float _rtCamRightSnapStep = 15f;
        [SerializeField]
        private float _rtCamUpSnapStep = 15f;
        [SerializeField]
        private GizmoPlaneSlider3DSettings[] _rtSliderSettings = new GizmoPlaneSlider3DSettings[3];
        [SerializeField]
        private GizmoPlaneSlider2DSettings _rtCamLookSliderSettings = new GizmoPlaneSlider2DSettings();
        [SerializeField]
        private float _scUniformSnapStep = 0.1f;
        [SerializeField]
        private GizmoLineSlider3DSettings[] _scSglSliderSettings = new GizmoLineSlider3DSettings[6];
        [SerializeField]
        private GizmoPlaneSlider3DSettings[] _scDblSliderSettings = new GizmoPlaneSlider3DSettings[3];

        public GizmoObjectVertexSnapSettings VertexSnapSettings => _mvVertexSnapSettings;
        public float MvLineSliderHoverEps => _mvSglSliderSettings[0].LineHoverEps;
        public float MvBoxSliderHoverEps => _mvSglSliderSettings[0].BoxHoverEps;
        public float MvCylinderSliderHoverEps => _mvSglSliderSettings[0].CylinderHoverEps;
        public float MvXSnapStep => _mvSglSliderSettings[0].OffsetSnapStep;
        public float MvYSnapStep => _mvSglSliderSettings[1].OffsetSnapStep;
        public float MvZSnapStep => _mvSglSliderSettings[2].OffsetSnapStep;
        public float MvDragSensitivity => _mvSglSliderSettings[0].OffsetSensitivity;
        public float RtAxisLineHoverEps => _rtSliderSettings[0].BorderLineHoverEps;
        public float RtAxisTorusHoverEps => _rtSliderSettings[0].BorderTorusHoverEps;
        public float RtCamLookLineHoverEps => _rtCamLookSliderSettings.BorderLineHoverEps;
        public float RtCamLookThickHoverEps => _rtCamLookSliderSettings.ThickBorderPolyHoverEps;
        public bool RtCanHoverCulledPixels { get => default; }
        public GizmoSnapMode RtSnapMode => _rtSliderSettings[0].RotationSnapMode;
        public float RtXSnapStep => _rtSliderSettings[0].RotationSnapStep;
        public float RtYSnapStep => _rtSliderSettings[1].RotationSnapStep;
        public float RtZSnapStep => _rtSliderSettings[2].RotationSnapStep;
        public float RtCamRightSnapStep => _rtCamRightSnapStep;
        public float RtCamUpSnapStep => _rtCamUpSnapStep;
        public float RtCamLookSnapStep => _rtCamLookSliderSettings.RotationSnapStep;
        public float RtDragSensitivity => _rtSliderSettings[0].RotationSensitivity;
        public float ScLineSliderHoverEps => _scSglSliderSettings[0].LineHoverEps;
        public float ScBoxSliderHoverEps => _scSglSliderSettings[0].BoxHoverEps;
        public float ScCylinderSliderHoverEps => _scSglSliderSettings[0].CylinderHoverEps;
        public float ScXSnapStep => _scSglSliderSettings[0].ScaleSnapStep;
        public float ScYSnapStep => _scSglSliderSettings[1].ScaleSnapStep;
        public float ScZSnapStep => _scSglSliderSettings[2].ScaleSnapStep;
        public float ScXYSnapStep => _scDblSliderSettings[0].ProportionalScaleSnapStep;
        public float ScYZSnapStep => _scDblSliderSettings[1].ProportionalScaleSnapStep;
        public float ScZXSnapStep => _scDblSliderSettings[2].ProportionalScaleSnapStep;
        public float ScUniformSnapStep => _scUniformSnapStep;
        public float ScDragSensitivity => _scSglSliderSettings[0].ScaleSensitivity;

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

        public UniversalGizmoSettings3D() { }

        public void SetMvLineSliderHoverEps(float eps) { }
        public void SetMvBoxSliderHoverEps(float eps) { }
        public void SetMvCylinderSliderHoverEps(float eps) { }
        public void SetMvXSnapStep(float snapStep) { }
        public void SetMvYSnapStep(float snapStep) { }
        public void SetMvZSnapStep(float snapStep) { }
        public void SetMvDragSensitivity(float sensitivity) { }
        public void ConnectMvSliderSettings(GizmoLineSlider3D slider, int axisIndex, AxisSign axisSign) { }
        public void ConnectMvDblSliderSettings(GizmoPlaneSlider3D dblSlider, PlaneId planeId) { }
        public void Inherit(MoveGizmoSettings3D settings) { }
        private GizmoLineSlider3DSettings GetMvSglSliderSettings(int axisIndex, AxisSign axisSign) { return default; }
        private GizmoPlaneSlider3DSettings GetMvDblSliderSettings(PlaneId planeId) { return default; }
        public void SetRtCanHoverCulledPixels(bool canHover) { }
        public void SetRtAxisLineHoverEps(float eps) { }
        public void SetRtAxisTorusHoverEps(float eps) { }
        public void SetRtCamLookLineHoverEps(float eps) { }
        public void SetRtCamLookThickHoverEps(float eps) { }
        public void SetRtAxisSnapStep(int axisIndex, float snapStep) { }
        public void SetRtCamRightSnapStep(float snapStep) { }
        public void SetRtCamUpSnapStep(float snapStep) { }
        public void SetRtCamLookSnapStep(float snapStep) { }
        public void SetRtSnapMode(GizmoSnapMode snapMode) { }
        public void SetRtDragSensitivity(float sensitivity) { }
        public void ConnectRtSliderSettings(GizmoPlaneSlider3D slider, int axisIndex) { }

        public void ConnectRtCamLookSliderSettings(GizmoPlaneSlider2D slider)
        {
            slider.SharedSettings = _rtCamLookSliderSettings;
        }

        public void Inherit(RotationGizmoSettings3D settings) { }
        public void SetScLineSliderHoverEps(float eps) { }
        public void SetScBoxSliderHoverEps(float eps) { }
        public void SetScCylinderSliderHoverEps(float eps) { }
        public void SetScXSnapStep(float snapStep) { }
        public void SetScYSnapStep(float snapStep) { }
        public void SetScZSnapStep(float snapStep) { }
        public void SetScXYSnapStep(float snapStep) { }
        public void SetScYZSnapStep(float snapStep) { }
        public void SetScZXSnapStep(float snapStep) { }
        public void SetScUniformScaleSnapStep(float snapStep) { }
        public void SetScDragSensitivity(float sensitivity) { }
        public void ConnectScSliderSettings(GizmoLineSlider3D slider, int axisIndex, AxisSign axisSign) { }
        public void ConnectScDblSliderSettings(GizmoPlaneSlider3D dblSlider, PlaneId planeId) { }
        public void Inherit(ScaleGizmoSettings3D settings) { }
        private GizmoLineSlider3DSettings GetScSglSliderSettings(int axisIndex, AxisSign axisSign) { return default; }
        private GizmoPlaneSlider3DSettings GetScDblSliderSettings(PlaneId planeId) { return default; }
    }
}
