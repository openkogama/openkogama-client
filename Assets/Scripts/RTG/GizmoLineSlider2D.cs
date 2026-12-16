using System;
using UnityEngine;

namespace RTG
{
    public class GizmoLineSlider2D : GizmoSlider
    {
        private SegmentShape2D _segment;
        private QuadShape2D _quad;
        private int _segmentIndex;
        private int _quadIndex;
        private GizmoDragChannel _dragChannel;
        private GizmoSglAxisOffsetDrag3D _offsetDrag;
        private Vector3 _offsetDragOrigin;
        private GizmoSglAxisRotationDrag3D _rotationDrag;
        private GizmoRotationArc2D _rotationArc;
        private GizmoSglAxisScaleDrag3D _scaleDrag;
        private Vector3 _scaleDragOrigin;
        private Vector3 _scaleAxis;
        private int _scaleDragAxisIndex;
        private IGizmoDragSession _selectedDragSession;
        private GizmoCap2D _cap2D;
        private GizmoTransform _transform;
        private GizmoTransformAxisMap2D _directionAxisMap;
        private GizmoOverrideColor _overrideFillColor;
        private GizmoOverrideColor _overrideBorderColor;
        private GizmoLineSlider2DControllerData _controllerData;
        private IGizmoLineSlider2DController[] _controllers;
        private GizmoLineSlider2DSettings _settings;
        private GizmoLineSlider2DSettings _sharedSettings;
        private GizmoLineSlider2DLookAndFeel _lookAndFeel;
        private GizmoLineSlider2DLookAndFeel _sharedLookAndFeel;

        public Quaternion Rotation { get => default; }
        public float RotationDegrees => _transform.Rotation2DDegrees;
        public Vector2 StartPosition { get => default; set { } }
        public Vector2 Direction => _directionAxisMap.Axis;
        public Vector3 OffsetDragOrigin { get => default; set { } }
        public Vector3 ScaleDragOrigin { get => default; set { } }
        public int ScaleDragAxisIndex { get => default; set { } }
        public int Cap2DHandleId => _cap2D.Handle.Id;
        public bool IsDragged { get => default; }
        public bool IsMoving { get => default; }
        public bool IsRotating { get => default; }
        public bool IsScaling { get => default; }
        public bool Is2DCapVisible => _cap2D.IsVisible;
        public bool Is2DCapHoverable => _cap2D.IsHoverable;
        public Vector3 TotalDragOffset { get => default; }
        public Vector3 RelativeDragOffset { get => default; }
        public float TotalDragRotation => _rotationDrag.TotalRotation;
        public float RelativeDragRotation => _rotationDrag.RelativeRotation;
        public float TotalDragScale => _scaleDrag.TotalScale;
        public float RelativeDragScale => _scaleDrag.RelativeScale;
        public GizmoOverrideColor OverrideFillColor => _overrideFillColor;
        public GizmoOverrideColor OverrideBorderColor => _overrideBorderColor;
        public GizmoLineSlider2DSettings Settings { get => default; }

        public GizmoLineSlider2DSettings SharedSettings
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

        public GizmoLineSlider2DLookAndFeel LookAndFeel { get => default; }

        public GizmoLineSlider2DLookAndFeel SharedLookAndFeel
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

        public GizmoLineSlider2D(Gizmo gizmo, int handleId, int capHandleId) : base(default(Gizmo), default(int)) { }

        public override void SetSnapEnabled(bool isEnabled)
        {
            _offsetDrag.IsSnapEnabled = isEnabled;
            _rotationDrag.IsSnapEnabled = isEnabled;
            _scaleDrag.IsSnapEnabled = isEnabled;
        }

        public void Set2DCapVisible(bool isVisible) { }
        public void Set2DCapHoverable(bool isHoverable) { }
        public Vector2 GetRealDirection() { return default; }
        public float GetRealLength() { return default; }
        public Vector2 GetRealEndPosition() { return default; }
        public float GetRealBoxThickness() { return default; }
        public void MapDirection(int axisIndex, AxisSign axisSign) { }
        public void SetDirection(Vector2 directionAxis) { }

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
        public override void Render(Camera camera) { }
        public void Refresh() { }
        protected override void OnVisibilityStateChanged() { }
        protected override void OnHoverableStateChanged() { }
        private void OnGizmoPreUpdateBegin(Gizmo gizmo) { }
        private void OnGizmoAttemptHandleDragBegin(Gizmo gizmo, int handleId) { }
        private void OnTransformChanged(GizmoTransform transform, GizmoTransform.ChangeData changeData) { }
        private void OnGizmoHandleHoverEnter(Gizmo gizmo, int handleId) { }
        private void OnGizmoHandleHoverExit(Gizmo gizmo, int handleId) { }
        private void OnGizmoHandleDragUpdate(Gizmo gizmo, int handleId) { }
        private void SetupSharedLookAndFeel() { }

        private void OnGizmoPostEnabled(Gizmo gizmo)
        {
            Refresh();
        }
    }
}
