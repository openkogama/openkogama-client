using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class GizmoPlaneSlider2D : GizmoSlider
    {
        private int _quadIndex;
        private int _circleIndex;
        private int _polygonIndex;
        private QuadShape2D _quad;
        private CircleShape2D _circle;
        private PolygonShape2D _polygon;
        private GizmoQuad2DBorder _quadBorder;
        private GizmoCircle2DBorder _circleBorder;
        private GizmoPolygon2DBorder _polygonBorder;
        private bool _isBorderVisible;
        private bool _isBorderHoverable;
        private GizmoTransform _transform;
        private GizmoDragChannel _dragChannel;
        private IGizmoDragSession _selectedDragSession;
        private GizmoDblAxisOffsetDrag3D _offsetDrag;
        private Vector3 _offsetDragOrigin;
        private GizmoSglAxisRotationDrag3D _rotationDrag;
        private GizmoRotationArc2D _rotationArc;
        private GizmoDblAxisScaleDrag3D _scaleDrag;
        private Vector3 _scaleDragOrigin;
        private Vector3 _scaleAxisRight;
        private Vector3 _scaleAxisUp;
        private int _scaleDragAxisIndexRight;
        private int _scaleDragAxisIndexUp;
        private GizmoPlaneSlider2DControllerData _controllerData;
        private IGizmoPlaneSlider2DController[] _controllers;
        private GizmoPlaneSlider2DSettings _settings;
        private GizmoPlaneSlider2DSettings _sharedSettings;
        private GizmoPlaneSlider2DLookAndFeel _lookAndFeel;
        private GizmoPlaneSlider2DLookAndFeel _sharedLookAndFeel;

        public GizmoPlaneSlider2DSettings Settings { get => default; }
        public GizmoPlaneSlider2DSettings SharedSettings { get => default; set { } }
        public GizmoPlaneSlider2DLookAndFeel LookAndFeel { get => default; }
        public GizmoPlaneSlider2DLookAndFeel SharedLookAndFeel { get => default; set { } }
        public Vector2 Position { get => default; set { } }
        public Vector2 PolyCenter { get => default; }
        public Quaternion Rotation { get => default; }
        public float RotationDegrees { get => default; set { } }
        public Vector2 Right { get => default; }
        public Vector2 Up { get => default; }
        public Vector3 OffsetDragOrigin { get => default; set { } }
        public GizmoDragChannel DragChannel { get => default; }
        public Vector3 ScaleDragOrigin { get => default; set { } }
        public int ScaleDragAxisIndexRight { get => default; set { } }
        public int ScaleDragAxisIndexUp { get => default; set { } }
        public Vector3 TotalDragOffset { get => default; }
        public Vector3 RelativeDragOffset { get => default; }
        public float TotalDragRotation { get => default; }
        public float RelativeDragRotation { get => default; }
        public float TotalDragScaleRight { get => default; }
        public float RelativeDragScaleRight { get => default; }
        public float TotalDragScaleUp { get => default; }
        public float RelativeDragScaleUp { get => default; }
        public bool IsBorderVisible { get => default; }
        public bool IsBorderHoverable { get => default; }
        public bool IsDragged { get => default; }
        public bool IsMoving { get => default; }
        public bool IsRotating { get => default; }
        public bool IsScaling { get => default; }

        public GizmoPlaneSlider2D(Gizmo gizmo, int handleId) : base(default(Gizmo), default(int)) { }

        public void SetBorderVisible(bool isVisible) { }
        public void SetBorderHoverable(bool isHoverable) { }
        public override void SetSnapEnabled(bool isEnabled) { }
        public void SetPolyCwPoints(List<Vector2> cwPoints, bool isClosed) { }
        public void MakePolySphereBorder(Vector3 sphereCenter, float sphereRadius, int numPoints, Camera camera) { }
        public float GetRealQuadWidth() { return default; }
        public float GetRealQuadHeight() { return default; }
        public Vector2 GetRealQuadSize() { return default; }
        public float GetRealCircleRadius() { return default; }
        public Vector2 GetRealExtentPoint(Shape2DExtentPoint extentPt) { return default; }
        public void SetDragChannel(GizmoDragChannel dragChannel) { }
        public void AddTargetTransform(GizmoTransform transform) { }
        public void AddTargetTransform(GizmoTransform transform, GizmoDragChannel dragChannel) { }
        public void RemoveTargetTransform(GizmoTransform transform) { }
        public void RemoveTargetTransform(GizmoTransform transform, GizmoDragChannel dragChannel) { }
        public override void Render(Camera camera) { }
        public void Refresh() { }
        protected override void OnVisibilityStateChanged() { }
        protected override void OnHoverableStateChanged() { }
        private void OnGizmoPreUpdateBegin(Gizmo gizmo) { }
        private void OnTransformChanged(GizmoTransform transform, GizmoTransform.ChangeData changeData) { }
        private void OnGizmoAttemptHandleDragBegin(Gizmo gizmo, int handleId) { }
        private void OnGizmoHandleDragUpdate(Gizmo gizmo, int handleId) { }
        private void OnGizmoPostEnabled(Gizmo gizmo) { }
    }
}
