using System;
using UnityEngine;

namespace RTG
{
    public class GizmoLineSlider2D : GizmoSlider
    {
        private SegmentShape2D _segment = new SegmentShape2D();
        private QuadShape2D _quad = new QuadShape2D();
        private int _segmentIndex;
        private int _quadIndex;
        private GizmoDragChannel _dragChannel;
        private GizmoSglAxisOffsetDrag3D _offsetDrag = new GizmoSglAxisOffsetDrag3D();
        private Vector3 _offsetDragOrigin;
        private GizmoSglAxisRotationDrag3D _rotationDrag = new GizmoSglAxisRotationDrag3D();
        private GizmoRotationArc2D _rotationArc = new GizmoRotationArc2D();
        private GizmoSglAxisScaleDrag3D _scaleDrag = new GizmoSglAxisScaleDrag3D();
        private Vector3 _scaleDragOrigin;
        private Vector3 _scaleAxis;
        private int _scaleDragAxisIndex;
        private IGizmoDragSession _selectedDragSession;
        private GizmoCap2D _cap2D;
        private GizmoTransform _transform = new GizmoTransform();
        private GizmoTransformAxisMap2D _directionAxisMap = new GizmoTransformAxisMap2D();
        private GizmoOverrideColor _overrideFillColor = new GizmoOverrideColor();
        private GizmoOverrideColor _overrideBorderColor = new GizmoOverrideColor();
        private GizmoLineSlider2DControllerData _controllerData = new GizmoLineSlider2DControllerData();
        private IGizmoLineSlider2DController[] _controllers = new IGizmoLineSlider2DController[Enum.GetValues(typeof(GizmoLine2DType)).Length];
        private GizmoLineSlider2DSettings _settings = new GizmoLineSlider2DSettings();
        private GizmoLineSlider2DSettings _sharedSettings;
        private GizmoLineSlider2DLookAndFeel _lookAndFeel = new GizmoLineSlider2DLookAndFeel();
        private GizmoLineSlider2DLookAndFeel _sharedLookAndFeel;

        public Quaternion Rotation { get => default; }
        public float RotationDegrees => _transform.Rotation2DDegrees;
        public Vector2 StartPosition { get => default; set { } }
        public Vector2 Direction => _directionAxisMap.Axis;
        public Vector3 OffsetDragOrigin { get => default; set { } }
        public Vector3 ScaleDragOrigin { get => default; set { } }
        public int ScaleDragAxisIndex { get => default; set { } }
        public int Cap2DHandleId => _cap2D.HandleId;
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

        public GizmoLineSlider2D(Gizmo gizmo, int handleId, int capHandleId)
            : base(gizmo, handleId)
        {
            _segmentIndex = Handle.Add2DShape(_segment);
            _quadIndex = Handle.Add2DShape(_quad);
            _controllerData.Gizmo = Gizmo;
            _controllerData.Slider = this;
            _controllerData.SliderHandle = Handle;
            _controllerData.Segment = _segment;
            _controllerData.SegmentIndex = _segmentIndex;
            _controllerData.Quad = _quad;
            _controllerData.QuadIndex = _quadIndex;
            _controllers[(int)GizmoLine2DType.Thin] = new GizmoThinLineSlider2DController(_controllerData);
            _controllers[(int)GizmoLine2DType.Box] = new GizmoBoxLineSlider2DController(_controllerData);
            _cap2D = new GizmoCap2D(gizmo, capHandleId);
            SetupSharedLookAndFeel();
            SetDragChannel(GizmoDragChannel.Offset);
            AddTargetTransform(Gizmo.Transform);
            AddTargetTransform(_transform);
            _cap2D.RegisterTransformAsDragTarget(_offsetDrag);
            _cap2D.RegisterTransformAsDragTarget(_rotationDrag);
            _transform.Changed += OnTransformChanged;
            _transform.SetParent(gizmo.Transform);
            Gizmo.PreUpdateBegin += OnGizmoPreUpdateBegin;
            Gizmo.PreDragUpdate += OnGizmoHandleDragUpdate;
            Gizmo.PreDragBeginAttempt += OnGizmoAttemptHandleDragBegin;
            Gizmo.PreHoverEnter += OnGizmoHandleHoverEnter;
            Gizmo.PreHoverExit += OnGizmoHandleHoverExit;
            Gizmo.PostEnabled += OnGizmoPostEnabled;
        }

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
