using System;
using UnityEngine;

namespace RTG
{
    public class GizmoCap3D : GizmoCap
    {
        private int _coneIndex;
        private ConeShape3D _cone = new ConeShape3D();
        private int _pyramidIndex;
        private PyramidShape3D _pyramid = new PyramidShape3D();
        private int _boxIndex;
        private BoxShape3D _box = new BoxShape3D();
        private int _sphereIndex;
        private SphereShape3D _sphere = new SphereShape3D();
        private int _trPrismIndex;
        private TriangPrismShape3D _trPrism = new TriangPrismShape3D();
        private GizmoCap3DControllerData _controllerData = new GizmoCap3DControllerData();
        private IGizmoCap3DController[] _controllers = new IGizmoCap3DController[Enum.GetValues(typeof(GizmoCap3DType)).Length];
        private GizmoTransform _transform = new GizmoTransform();
        private GizmoOverrideColor _overrideColor = new GizmoOverrideColor();
        private GizmoCap3DLookAndFeel _lookAndFeel = new GizmoCap3DLookAndFeel();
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

        public GizmoCap3D(Gizmo gizmo, int handleId)
            : base(gizmo, handleId)
        {
            _coneIndex = Handle.Add3DShape(_cone);
            _pyramidIndex = Handle.Add3DShape(_pyramid);
            _boxIndex = Handle.Add3DShape(_box);
            _sphereIndex = Handle.Add3DShape(_sphere);
            _trPrismIndex = Handle.Add3DShape(_trPrism);
            SetZoomFactorTransform(_transform);
            _controllerData.Gizmo = Gizmo;
            _controllerData.Cap = this;
            _controllerData.CapHandle = Handle;
            _controllerData.Cone = _cone;
            _controllerData.ConeIndex = _coneIndex;
            _controllerData.Pyramid = _pyramid;
            _controllerData.PyramidIndex = _pyramidIndex;
            _controllerData.Box = _box;
            _controllerData.BoxIndex = _boxIndex;
            _controllerData.Sphere = _sphere;
            _controllerData.SphereIndex = _sphereIndex;
            _controllerData.TrPrism = _trPrism;
            _controllerData.TrPrismIndex = _trPrismIndex;
            _controllers[(int)GizmoCap3DType.Cone] = new GizmoConeCap3DController(_controllerData);
            _controllers[(int)GizmoCap3DType.Pyramid] = new GizmoPyramidCap3DController(_controllerData);
            _controllers[(int)GizmoCap3DType.Box] = new GizmoBoxCap3DController(_controllerData);
            _controllers[(int)GizmoCap3DType.Sphere] = new GizmoSphereCap3DController(_controllerData);
            _controllers[(int)GizmoCap3DType.TriangPrism] = new GizmoTriPrismCap3DController(_controllerData);
            _transform.Changed += OnTransformChanged;
            _transform.SetParent(Gizmo.Transform);
            Gizmo.PreUpdateBegin += OnGizmoPreUpdateBegin;
            Gizmo.PostEnabled += OnGizmoPostEnabled;
            Gizmo.PostDisabled += OnGizmoPostDisabled;
        }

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
