using System;
using UnityEngine;

namespace RTG
{
    [Serializable]
    public class MoveGizmoSettings3D : Settings
    {
        [SerializeField]
        private GizmoObjectVertexSnapSettings _vertexSnapSettings;
        [SerializeField]
        private GizmoLineSlider3DSettings[] _sglSliderSettings;
        [SerializeField]
        private GizmoPlaneSlider3DSettings[] _dblSliderSettings;

        public GizmoObjectVertexSnapSettings VertexSnapSettings { get => default; }
        public float LineSliderHoverEps { get => default; }
        public float BoxSliderHoverEps { get => default; }
        public float CylinderSliderHoverEps { get => default; }
        public float XSnapStep { get => default; }
        public float YSnapStep { get => default; }
        public float ZSnapStep { get => default; }
        public float DragSensitivity { get => default; }

        public MoveGizmoSettings3D() { }

        public void SetLineSliderHoverEps(float eps) { }
        public void SetBoxSliderHoverEps(float eps) { }
        public void SetCylinderSliderHoverEps(float eps) { }
        public void SetXSnapStep(float snapStep) { }
        public void SetYSnapStep(float snapStep) { }
        public void SetZSnapStep(float snapStep) { }
        public void SetDragSensitivity(float sensitivity) { }
        public void ConnectSliderSettings(GizmoLineSlider3D slider, int axisIndex, AxisSign axisSign) { }
        public void ConnectDblSliderSettings(GizmoPlaneSlider3D dblSlider, PlaneId planeId) { }
        private GizmoLineSlider3DSettings GetSglSliderSettings(int axisIndex, AxisSign axisSign) { return default; }
        private GizmoPlaneSlider3DSettings GetDblSliderSettings(PlaneId planeId) { return default; }
    }
}
