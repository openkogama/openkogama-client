using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class GizmoLineSlider3D : GizmoSlider
    {
        private SegmentShape3D _segment = new SegmentShape3D();
        private BoxShape3D _box = new BoxShape3D();
        private CylinderShape3D _cylinder = new CylinderShape3D();
        private int _segmentIndex;
        private int _boxIndex;
        private int _cylinderIndex;
        private IGizmoLineSlider3DController[] _controllers = new IGizmoLineSlider3DController[Enum.GetValues(typeof(GizmoLine3DType)).Length];
        private GizmoLineSlider3DControllerData _controllerData = new GizmoLineSlider3DControllerData();
        private GizmoDragChannel _dragChannel = GizmoDragChannel.Scale;
        private GizmoSglAxisOffsetDrag3D _offsetDrag = new GizmoSglAxisOffsetDrag3D();
        private GizmoSglAxisRotationDrag3D _rotationDrag = new GizmoSglAxisRotationDrag3D();
        private GizmoRotationArc3D _rotationArc = new GizmoRotationArc3D();
        private GizmoSglAxisScaleDrag3D _scaleDrag = new GizmoSglAxisScaleDrag3D();
        private int _scaleDragAxisIndex;
        private List<GizmoScalerHandle> _scalerHandles = new List<GizmoScalerHandle>();
        private IGizmoDragSession _selectedDragSession;
        private GizmoCap3D _cap3D;
        private GizmoTransform _transform = new GizmoTransform();
        private GizmoTransformAxisMap3D _directionAxisMap = new GizmoTransformAxisMap3D();
        private GizmoTransformAxisMap3D _dragRotationAxisMap = new GizmoTransformAxisMap3D();
        private GizmoOverrideColor _overrideColor = new GizmoOverrideColor();
        private GizmoLineSlider3DSettings _settings = new GizmoLineSlider3DSettings();
        private GizmoLineSlider3DSettings _sharedSettings;
        private GizmoLineSlider3DLookAndFeel _lookAndFeel = new GizmoLineSlider3DLookAndFeel();
        private GizmoLineSlider3DLookAndFeel _sharedLookAndFeel;

        public Vector3 Direction { get => default; }
        public Vector3 DragRotationAxis { get => default; }
        public int ScaleDragAxisIndex { get => default; set { } }
        public Vector3 StartPosition { get => default; set { } }
        public GizmoDragChannel DragChannel => _dragChannel;
        public bool IsDragged { get => default; }
        public bool IsMoving { get => default; }
        public bool IsRotating { get => default; }
        public bool IsScaling { get => default; }
        public bool Is3DCapVisible => _cap3D.IsVisible;
        public bool Is3DCapHoverable => _cap3D.IsHoverable;
        public int Cap3DHandleId => _cap3D.HandleId;
        public Vector3 TotalDragOffset { get => default; }
        public Vector3 RelativeDragOffset { get => default; }
        public float TotalDragRotation => _rotationDrag.TotalRotation;
        public float RelativeDragRotation => _rotationDrag.RelativeRotation;
        public float TotalDragScale => _scaleDrag.TotalScale;
        public float RelativeDragScale => _scaleDrag.RelativeScale;
        public GizmoOverrideColor OverrideColor => _overrideColor;
        public GizmoOverrideColor Cap3DOverrideColor => _cap3D.OverrideColor;
        public GizmoLineSlider3DSettings Settings { get => default; }

        public GizmoLineSlider3DSettings SharedSettings
        {
            get
            {
                return _sharedSettings;
            }
            set
            {
                _sharedSettings = value;
            }
        }

        public GizmoLineSlider3DLookAndFeel LookAndFeel { get => default; }

        public GizmoLineSlider3DLookAndFeel SharedLookAndFeel
        {
            get
            {
                return _sharedLookAndFeel;
            }
            set
            {
                _sharedLookAndFeel = value;
                SetupSharedLookAndFeel();
            }
        }

        public GizmoLineSlider3D(Gizmo gizmo, int handleId, int capHandleId)
            : base(gizmo, handleId)
        {
            _segmentIndex = Handle.Add3DShape(_segment);
            _boxIndex = Handle.Add3DShape(_box);
            _cylinderIndex = Handle.Add3DShape(_cylinder);
            _cap3D = new GizmoCap3D(Gizmo, capHandleId);
            SetupSharedLookAndFeel();
            MapDirection(0, AxisSign.Positive);
            SetDragChannel(GizmoDragChannel.Offset);
            _controllerData.Gizmo = Gizmo;
            _controllerData.Slider = this;
            _controllerData.SliderHandle = Handle;
            _controllerData.Segment = _segment;
            _controllerData.Box = _box;
            _controllerData.Cylinder = _cylinder;
            _controllerData.SegmentIndex = _segmentIndex;
            _controllerData.BoxIndex = _boxIndex;
            _controllerData.CylinderIndex = _cylinderIndex;
            _controllers[(int)GizmoLine3DType.Thin] = new GizmoThinLineSlider3DController(_controllerData);
            _controllers[(int)GizmoLine3DType.Box] = new GizmoBoxLineSlider3DController(_controllerData);
            _controllers[(int)GizmoLine3DType.Cylinder] = new GizmoCylinderLineSlider3DController(_controllerData);
            _transform.Changed += OnTransformChanged;
            Gizmo.PreUpdateBegin += OnGizmoPreUpdateBegin;
            Gizmo.PreDragBeginAttempt += OnGizmoAttemptHandleDragBegin;
            Gizmo.PreHoverEnter += OnGizmoHandleHoverEnter;
            Gizmo.PreHoverExit += OnGizmoHandleHoverExit;
            Gizmo.PostEnabled += OnGizmoPostEnabled;
            Gizmo.PostDisabled += OnGizmoPostDisabled;
            AddTargetTransform(_transform);
            AddTargetTransform(Gizmo.Transform);
            _cap3D.RegisterTransformAsDragTarget(_offsetDrag);
            _cap3D.RegisterTransformAsDragTarget(_rotationDrag);
            _cap3D.RegisterTransformAsDragTarget(_scaleDrag);
            _transform.SetParent(Gizmo.Transform);
        }

        public bool IsScalerHandleRegistered(int handleId) { return default; }
        public bool IsScalerHandleRegistered(int handleId, int scaleDragAxisIndex) { return default; }
        public void RegisterScalerHandle(int handleId, IEnumerable<int> scaleDragAxisIndices) { }
        public void UnregisterScalerHandle(int handleId) { }

        public override void SetSnapEnabled(bool isEnabled)
        {
            _offsetDrag.IsSnapEnabled = isEnabled;
            _rotationDrag.IsSnapEnabled = isEnabled;
            _scaleDrag.IsSnapEnabled = isEnabled;
        }

        public void Set3DCapVisible(bool isVisible) { }
        public void Set3DCapHoverable(bool isHoverable) { }
        public void SetZoomFactorTransform(GizmoTransform transform) { }
        public float GetZoomFactor(Camera camera) { return default; }
        public Vector3 GetRealDirection() { return default; }
        public float GetRealSizeAlongDirection(Camera camera, Vector3 direction) { return default; }
        public float GetRealLength(float zoomFactor) { return default; }
        public float GetRealLengthWith3DCap(float zoomFactor) { return default; }
        public Vector3 GetRealEndPosition(float zoomFactor) { return default; }
        public Vector3 GetRealEndPositionWith3DCap(float zoomFactor) { return default; }
        public float GetRealBoxHeight(float zoomFactor) { return default; }
        public float GetRealBoxDepth(float zoomFactor) { return default; }
        public float GetRealCylinderRadius(float zoomFactor) { return default; }
        public void MapDirection(int axisIndex, AxisSign axisSign) { }
        public void MapDragRotationAxis(GizmoTransform mapTransform, int axisIndex, AxisSign axisSign) { }
        public void UnmapDragRotationAxis() { }
        public void SetDirection(Vector3 directionAxis) { }
        public void SetDragRotationAxis(Vector3 rotationAxis) { }

        public void AddTargetTransform(GizmoTransform transform)
        {
            _offsetDrag.AddTargetTransform(transform);
            _rotationDrag.AddTargetTransform(transform);
            _scaleDrag.AddTargetTransform(transform);
        }

        public void AddTargetTransform(GizmoTransform transform, GizmoDragChannel dragChannel) { }

        public void RemoveTargetTransform(GizmoTransform transform)
        {
            _offsetDrag.RemoveTargetTransform(transform);
            _rotationDrag.RemoveTargetTransform(transform);
            _scaleDrag.RemoveTargetTransform(transform);
        }

        public void RemoveTargetTransform(GizmoTransform transform, GizmoDragChannel dragChannel) { }
        public void SetDragChannel(GizmoDragChannel dragChannel) { }
        public void ApplyZoomFactor(Camera camera) { }
        public override void Render(Camera camera) { }
        public void Refresh() { }
        protected override void OnVisibilityStateChanged() { }
        protected override void OnHoverableStateChanged() { }
        private void OnGizmoPreUpdateBegin(Gizmo gizmo) { }
        private void OnGizmoAttemptHandleDragBegin(Gizmo gizmo, int handleId) { }
        private void OnTransformChanged(GizmoTransform transform, GizmoTransform.ChangeData changeData) { }
        private void OnGizmoHandleHoverEnter(Gizmo gizmo, int handleId) { }

        private void OnGizmoPostEnabled(Gizmo gizmo)
        {
            Refresh();
        }

        private void OnGizmoPostDisabled(Gizmo gizmo)
        {
            _overrideColor.IsActive = false;
            _cap3D.OverrideColor.IsActive = false;
        }

        private void OnGizmoHandleHoverExit(Gizmo gizmo, int handleId) { }
        private void SetupSharedLookAndFeel() { }
    }
}
