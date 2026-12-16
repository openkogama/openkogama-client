using System;
using UnityEngine;

namespace RTG
{
    public class GizmoPlaneSlider3D : GizmoSlider
    {
        private int _quadIndex;
        private int _raTriangleIndex;
        private int _circleIndex;
        private QuadShape3D _quad;
        private RightAngTriangle3D _raTriangle;
        private CircleShape3D _circle;
        private GizmoQuad3DBorder _quadBorder;
        private GizmoRATriangle3DBorder _raTriangleBorder;
        private GizmoCircle3DBorder _circleBorder;
        private bool _isBorderHoverable;
        private bool _isBorderVisible;
        private GizmoTransform _transform;
        private GizmoDragChannel _dragChannel;
        private IGizmoDragSession _selectedDragSession;
        private GizmoDblAxisOffsetDrag3D _dblAxisOffsetDrag;
        private GizmoSglAxisRotationDrag3D _rotationDrag;
        private GizmoRotationArc3D _rotationArc;
        private GizmoDblAxisScaleDrag3D _scaleDrag;
        private int _scaleDragAxisIndexRight;
        private int _scaleDragAxisIndexUp;
        private GizmoPlaneSlider3DControllerData _controllerData;
        private IGizmoPlaneSlider3DController[] _controllers;
        private GizmoPlaneSlider3DSettings _settings;
        private GizmoPlaneSlider3DSettings _sharedSettings;
        private GizmoPlaneSlider3DLookAndFeel _lookAndFeel;
        private GizmoPlaneSlider3DLookAndFeel _sharedLookAndFeel;

        public GizmoPlaneSlider3DSettings Settings { get => default; }

        public GizmoPlaneSlider3DSettings SharedSettings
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

        public GizmoPlaneSlider3DLookAndFeel LookAndFeel { get => default; }

        public GizmoPlaneSlider3DLookAndFeel SharedLookAndFeel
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

        public Plane Plane { get => default; }
        public Vector3 Position { get => default; set { } }
        public Quaternion Rotation { get => default; set { } }
        public Quaternion LocalRotation { get => default; set { } }
        public Vector3 Right { get => default; }
        public Vector3 Up { get => default; }
        public Vector3 Look { get => default; }
        public Vector3 Normal { get => default; }
        public GizmoDragChannel DragChannel => _dragChannel;
        public int ScaleDragAxisIndexRight { get => default; set { } }
        public int ScaleDragAxisIndexUp { get => default; set { } }
        public Vector3 TotalDragOffset { get => default; }
        public Vector3 RelativeDragOffset { get => default; }
        public float TotalDragRotation => _rotationDrag.TotalRotation;
        public float RelativeDragRotation => _rotationDrag.RelativeRotation;
        public float TotalDragScaleRight => _scaleDrag.TotalScale0;
        public float RelativeDragScaleRight => _scaleDrag.RelativeScale0;
        public float TotalDragScaleUp => _scaleDrag.TotalScale1;
        public float RelativeDragScaleUp => _scaleDrag.RelativeScale1;
        public bool IsBorderVisible => _isBorderVisible;
        public bool IsBorderHoverable => _isBorderHoverable;
        public bool IsDragged { get => default; }
        public bool IsMoving { get => default; }
        public bool IsRotating { get => default; }
        public bool IsScaling { get => default; }

        public GizmoPlaneSlider3D(Gizmo gizmo, int handleId) : base(default(Gizmo), default(int)) { }

        public void SetBorderVisible(bool isVisible) { }
        public void SetBorderHoverable(bool isHoverable) { }

        public override void SetSnapEnabled(bool isEnabled)
        {
            _dblAxisOffsetDrag.IsSnapEnabled = isEnabled;
            _rotationDrag.IsSnapEnabled = isEnabled;
            _scaleDrag.IsSnapEnabled = isEnabled;
        }

        public void SetZoomFactorTransform(GizmoTransform transform) { }
        public float GetZoomFactor(Camera camera) { return default; }
        public float GetRealQuadWidth(float zoomFactor) { return default; }
        public float GetRealQuadHeight(float zoomFactor) { return default; }
        public Vector2 GetRealQuadSize(float zoomFactor) { return default; }
        public float GetRealCircleRadius(float zoomFactor) { return default; }
        public float GetRealRATriXLength(float zoomFactor) { return default; }
        public float GetRealRATriYLength(float zoomFactor) { return default; }
        public Vector2 GetRealRATriSize(float zoomFactor) { return default; }
        public void AlignToQuadrant(GizmoTransform transform, PlaneId planeId, PlaneQuadrantId quadrantId, bool alignXToFirstAxis) { }
        public void MakeSliderPlane(GizmoTransform sliderPlaneTransform, PlaneId planeId, GizmoLineSlider3D firstAxisSlider, GizmoLineSlider3D secondAxisSlider, Camera camera) { }
        public Vector3 GetQuadCornerPosition(QuadCorner corner) { return default; }
        public void SetQuadCornerPosition(QuadCorner corner, Vector3 cornerPosition) { }
        public void ApplyZoomFactor(Camera camera) { }
        public void SetDragChannel(GizmoDragChannel dragChannel) { }

        public void AddTargetTransform(GizmoTransform transform)
        {
            _dblAxisOffsetDrag.AddTargetTransform(transform);
            _rotationDrag.AddTargetTransform(transform);
            _scaleDrag.AddTargetTransform(transform);
        }

        public void AddTargetTransform(GizmoTransform transform, GizmoDragChannel dragChannel) { }

        public void RemoveTargetTransform(GizmoTransform transform)
        {
            _dblAxisOffsetDrag.RemoveTargetTransform(transform);
            _rotationDrag.RemoveTargetTransform(transform);
            _scaleDrag.RemoveTargetTransform(transform);
        }

        public void RemoveTargetTransform(GizmoTransform transform, GizmoDragChannel dragChannel) { }
        public override void Render(Camera camera) { }
        public void Refresh() { }
        protected override void OnVisibilityStateChanged() { }

        protected override void OnHoverableStateChanged()
        {
            Handle.Set3DShapeHoverable(_quadIndex, IsHoverable);
            Handle.Set3DShapeHoverable(_raTriangleIndex, IsHoverable);
            Handle.Set3DShapeHoverable(_circleIndex, IsHoverable);
        }

        private void OnGizmoPreUpdateBegin(Gizmo gizmo) { }
        private void OnTransformChanged(GizmoTransform transform, GizmoTransform.ChangeData changeData) { }
        private void OnGizmoAttemptHandleDragBegin(Gizmo gizmo, int handleId) { }
        private void OnCanHoverHandle(int handleId, Gizmo gizmo, GizmoHandleHoverData hoverData, YesNoAnswer answer) { }

        private void OnGizmoPostEnabled(Gizmo gizmo)
        {
            Refresh();
        }
    }
}
