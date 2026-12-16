using System;
using UnityEngine;

namespace RTG
{
    public class GizmoCap3D : GizmoCap
    {
        private int _coneIndex;
        private ConeShape3D _cone;
        private int _pyramidIndex;
        private PyramidShape3D _pyramid;
        private int _boxIndex;
        private BoxShape3D _box;
        private int _sphereIndex;
        private SphereShape3D _sphere;
        private int _trPrismIndex;
        private TriangPrismShape3D _trPrism;
        private GizmoCap3DControllerData _controllerData;
        private IGizmoCap3DController[] _controllers = new IGizmoCap3DController[Enum.GetValues(typeof(GizmoCap3DType)).Length];
        private GizmoTransform _transform;
        private GizmoOverrideColor _overrideColor;
        private GizmoCap3DLookAndFeel _lookAndFeel;
        private GizmoCap3DLookAndFeel _sharedLookAndFeel;

        public Vector3 Position { get => default; set { } }
        public Quaternion Rotation { get => default; set { } }
        public GizmoOverrideColor OverrideColor => _overrideColor;
        public IGizmoDragSession DragSession { get => default; set { } }
        public GizmoCap3DLookAndFeel LookAndFeel { get => default; }

        public GizmoCap3DLookAndFeel SharedLookAndFeel
        {
            get
            {
                return _sharedLookAndFeel;
            }
            set
            {
                _sharedLookAndFeel = value;
            }
        }

        public GizmoCap3D(Gizmo gizmo, int handleId) : base(default(Gizmo), default(int)) { }

        public void RegisterTransformAsDragTarget(IGizmoDragSession dragSession) { }
        public void UnregisterTransformAsDragTarget(IGizmoDragSession dragSession) { }
        public void AlignTransformAxis(int axisIndex, AxisSign axisSign, Vector3 axis) { }
        public void SetZoomFactorTransform(GizmoTransform transform) { }
        public void CapSlider3D(Vector3 sliderDirection, Vector3 sliderEndPt) { }
        public void CapSlider3DInvert(Vector3 sliderDirection, Vector3 sliderEndPt) { }
        public float GetSliderAlignedRealLength(float zoomFactor) { return default; }
        public float GetZoomFactor(Camera camera) { return default; }
        public float GetRealConeHeight(float zoomFactor) { return default; }
        public float GetRealConeRadius(float zoomFactor) { return default; }
        public float GetRealPyramidWidth(float zoomFactor) { return default; }
        public float GetRealPyramidDepth(float zoomFactor) { return default; }
        public float GetRealPyramidHeight(float zoomFactor) { return default; }
        public float GetRealBoxWidth(float zoomFactor) { return default; }
        public float GetRealBoxHeight(float zoomFactor) { return default; }
        public float GetRealBoxDepth(float zoomFactor) { return default; }
        public Vector3 GetRealBoxSize(float zoomFactor) { return default; }
        public float GetRealSphereRadius(float zoomFactor) { return default; }
        public float GetRealTriPrismWidth(float zoomFactor) { return default; }
        public float GetRealTriPrismHeight(float zoomFactor) { return default; }
        public float GetRealTriPrismDepth(float zoomFactor) { return default; }
        public void ApplyZoomFactor(Camera camera) { }
        public override void Render(Camera camera) { }
        public void Refresh() { }
        protected override void OnVisibilityStateChanged() { }
        protected override void OnHoverableStateChanged() { }
        private void OnGizmoPreUpdateBegin(Gizmo gizmo) { }
        private void OnTransformChanged(GizmoTransform transform, GizmoTransform.ChangeData changeData) { }
        private void OnGizmoPostEnabled(Gizmo gizmo) { }

        private void OnGizmoPostDisabled(Gizmo gizmo)
        {
            _overrideColor.IsActive = false;
        }
    }
}
