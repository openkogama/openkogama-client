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
        private GizmoObjectVertexSnapSettings _mvVertexSnapSettings;
        [SerializeField]
        private GizmoLineSlider3DSettings[] _mvSglSliderSettings;
        [SerializeField]
        private GizmoPlaneSlider3DSettings[] _mvDblSliderSettings;
        [SerializeField]
        private float _rtCamRightSnapStep;
        [SerializeField]
        private float _rtCamUpSnapStep;
        [SerializeField]
        private GizmoPlaneSlider3DSettings[] _rtSliderSettings;
        [SerializeField]
        private GizmoPlaneSlider2DSettings _rtCamLookSliderSettings;
        [SerializeField]
        private float _scUniformSnapStep;
        [SerializeField]
        private GizmoLineSlider3DSettings[] _scSglSliderSettings;
        [SerializeField]
        private GizmoPlaneSlider3DSettings[] _scDblSliderSettings;

        public GizmoObjectVertexSnapSettings VertexSnapSettings { get => default; }
        public float MvLineSliderHoverEps { get => default; }
        public float MvBoxSliderHoverEps { get => default; }
        public float MvCylinderSliderHoverEps { get => default; }
        public float MvXSnapStep { get => default; }
        public float MvYSnapStep { get => default; }
        public float MvZSnapStep { get => default; }
        public float MvDragSensitivity { get => default; }
        public float RtAxisLineHoverEps { get => default; }
        public float RtAxisTorusHoverEps { get => default; }
        public float RtCamLookLineHoverEps { get => default; }
        public float RtCamLookThickHoverEps { get => default; }
        public bool RtCanHoverCulledPixels { get => default; }
        public GizmoSnapMode RtSnapMode { get => default; }
        public float RtXSnapStep { get => default; }
        public float RtYSnapStep { get => default; }
        public float RtZSnapStep { get => default; }
        public float RtCamRightSnapStep { get => default; }
        public float RtCamUpSnapStep { get => default; }
        public float RtCamLookSnapStep { get => default; }
        public float RtDragSensitivity { get => default; }
        public float ScLineSliderHoverEps { get => default; }
        public float ScBoxSliderHoverEps { get => default; }
        public float ScCylinderSliderHoverEps { get => default; }
        public float ScXSnapStep { get => default; }
        public float ScYSnapStep { get => default; }
        public float ScZSnapStep { get => default; }
        public float ScXYSnapStep { get => default; }
        public float ScYZSnapStep { get => default; }
        public float ScZXSnapStep { get => default; }
        public float ScUniformSnapStep { get => default; }
        public float ScDragSensitivity { get => default; }
        public UniversalGizmoSettingsCategory DisplayCategory { get => default; set { } }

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
        public void ConnectRtCamLookSliderSettings(GizmoPlaneSlider2D slider) { }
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
