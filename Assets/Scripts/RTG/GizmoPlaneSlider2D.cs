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
        private QuadShape2D _quad = new QuadShape2D();
        private CircleShape2D _circle = new CircleShape2D();
        private PolygonShape2D _polygon = new PolygonShape2D();
        private GizmoQuad2DBorder _quadBorder;
        private GizmoCircle2DBorder _circleBorder;
        private GizmoPolygon2DBorder _polygonBorder;
        private bool _isBorderVisible = true;
        private bool _isBorderHoverable = true;
        private GizmoTransform _transform = new GizmoTransform();
        private GizmoDragChannel _dragChannel = GizmoDragChannel.Offset;
        private IGizmoDragSession _selectedDragSession;
        private GizmoDblAxisOffsetDrag3D _offsetDrag = new GizmoDblAxisOffsetDrag3D();
        private Vector3 _offsetDragOrigin;
        private GizmoSglAxisRotationDrag3D _rotationDrag = new GizmoSglAxisRotationDrag3D();
        private GizmoRotationArc2D _rotationArc = new GizmoRotationArc2D();
        private GizmoDblAxisScaleDrag3D _scaleDrag = new GizmoDblAxisScaleDrag3D();
        private Vector3 _scaleDragOrigin;
        private Vector3 _scaleAxisRight;
        private Vector3 _scaleAxisUp;
        private int _scaleDragAxisIndexRight;
        private int _scaleDragAxisIndexUp = 1;
        private GizmoPlaneSlider2DControllerData _controllerData = new GizmoPlaneSlider2DControllerData();
        private IGizmoPlaneSlider2DController[] _controllers = new IGizmoPlaneSlider2DController[Enum.GetValues(typeof(GizmoPlane2DType)).Length];
        private GizmoPlaneSlider2DSettings _settings = new GizmoPlaneSlider2DSettings();
        private GizmoPlaneSlider2DSettings _sharedSettings;
        private GizmoPlaneSlider2DLookAndFeel _lookAndFeel = new GizmoPlaneSlider2DLookAndFeel();
        private GizmoPlaneSlider2DLookAndFeel _sharedLookAndFeel;

        public GizmoPlaneSlider2DSettings Settings { get => default; }

        public GizmoPlaneSlider2DSettings SharedSettings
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

        public GizmoPlaneSlider2DLookAndFeel LookAndFeel { get => default; }

        public GizmoPlaneSlider2DLookAndFeel SharedLookAndFeel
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

        public Vector2 Position { get => default; set { } }
        public Vector2 PolyCenter { get => default; }
        public Quaternion Rotation { get => default; }
        public float RotationDegrees { get => default; set { } }
        public Vector2 Right { get => default; }
        public Vector2 Up { get => default; }
        public Vector3 OffsetDragOrigin { get => default; set { } }
        public GizmoDragChannel DragChannel => _dragChannel;
        public Vector3 ScaleDragOrigin { get => default; set { } }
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

        public GizmoPlaneSlider2D(Gizmo gizmo, int handleId)
            : base(gizmo, handleId)
        {
            _quadIndex = Handle.Add2DShape(_quad);
            _circleIndex = Handle.Add2DShape(_circle);
            _polygonIndex = Handle.Add2DShape(_polygon);
            _quadBorder = new GizmoQuad2DBorder(this, Handle, _quad);
            _circleBorder = new GizmoCircle2DBorder(this, Handle, _circle);
            _polygonBorder = new GizmoPolygon2DBorder(this, Handle, _polygon);
            _controllerData.Gizmo = Gizmo;
            _controllerData.Slider = this;
            _controllerData.SliderHandle = Handle;
            _controllerData.QuadBorder = _quadBorder;
            _controllerData.Quad = _quad;
            _controllerData.QuadIndex = _quadIndex;
            _controllerData.CircleBorder = _circleBorder;
            _controllerData.Circle = _circle;
            _controllerData.CircleIndex = _circleIndex;
            _controllerData.PolygonBorder = _polygonBorder;
            _controllerData.Polygon = _polygon;
            _controllerData.PolygonIndex = _polygonIndex;
            _controllers[(int)GizmoPlane2DType.Quad] = new GizmoQuadPlaneSlider2DController(_controllerData);
            _controllers[(int)GizmoPlane2DType.Circle] = new GizmoCirclePlaneSlider2DController(_controllerData);
            _controllers[(int)GizmoPlane2DType.Polygon] = new GizmoPolygonPlaneSlider2DController(_controllerData);
            _transform.Changed += OnTransformChanged;
            Gizmo.PreUpdateBegin += OnGizmoPreUpdateBegin;
            Gizmo.PreDragBeginAttempt += OnGizmoAttemptHandleDragBegin;
            Gizmo.PreDragUpdate += OnGizmoHandleDragUpdate;
            Gizmo.PostEnabled += OnGizmoPostEnabled;
            AddTargetTransform(_transform);
            AddTargetTransform(Gizmo.Transform);
            _transform.SetParent(Gizmo.Transform);
            SetDragChannel(GizmoDragChannel.Offset);
        }

        public void SetBorderVisible(bool isVisible) { }
        public void SetBorderHoverable(bool isHoverable) { }

        public override void SetSnapEnabled(bool isEnabled)
        {
            _offsetDrag.IsSnapEnabled = isEnabled;
            _rotationDrag.IsSnapEnabled = isEnabled;
            _scaleDrag.IsSnapEnabled = isEnabled;
        }

        public void SetPolyCwPoints(List<Vector2> cwPoints, bool isClosed) { }
        public void MakePolySphereBorder(Vector3 sphereCenter, float sphereRadius, int numPoints, Camera camera) { }
        public float GetRealQuadWidth() { return default; }
        public float GetRealQuadHeight() { return default; }
        public Vector2 GetRealQuadSize() { return default; }
        public float GetRealCircleRadius() { return default; }
        public Vector2 GetRealExtentPoint(Shape2DExtentPoint extentPt) { return default; }
        public void SetDragChannel(GizmoDragChannel dragChannel) { }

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
        public override void Render(Camera camera) { }
        public void Refresh() { }
        protected override void OnVisibilityStateChanged() { }

        protected override void OnHoverableStateChanged()
        {
            Handle.Set2DShapeHoverable(_quadIndex, IsHoverable);
            Handle.Set2DShapeHoverable(_circleIndex, IsHoverable);
        }

        private void OnGizmoPreUpdateBegin(Gizmo gizmo) { }
        private void OnTransformChanged(GizmoTransform transform, GizmoTransform.ChangeData changeData) { }
        private void OnGizmoAttemptHandleDragBegin(Gizmo gizmo, int handleId) { }
        private void OnGizmoHandleDragUpdate(Gizmo gizmo, int handleId) { }
        private void OnGizmoPostEnabled(Gizmo gizmo) { }
    }
}
