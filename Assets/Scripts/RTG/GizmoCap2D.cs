using System;
using UnityEngine;

namespace RTG
{
    public class GizmoCap2D : GizmoCap
    {
        private int _quadIndex;
        private QuadShape2D _quad;
        private int _circleIndex;
        private CircleShape2D _circle;
        private int _arrowIndex;
        private ConeShape2D _arrow;
        private GizmoTransform _transform;
        private GizmoOverrideColor _overrideFillColor;
        private GizmoOverrideColor _overrideBorderColor;
        private GizmoCap2DControllerData _controllerData;
        private IGizmoCap2DController[] _controllers = new IGizmoCap2DController[Enum.GetValues(typeof(GizmoCap2DType)).Length];
        private GizmoCap2DLookAndFeel _lookAndFeel;
        private GizmoCap2DLookAndFeel _sharedLookAndFeel;

        public Vector2 Position { get => default; set { } }
        public Quaternion Rotation { get => default; }
        public float RotationDegrees { get => default; set { } }
        public GizmoOverrideColor OverrideFillColor => _overrideFillColor;
        public GizmoOverrideColor OverrideBorderColor => _overrideBorderColor;
        public IGizmoDragSession DragSession { get => default; set { } }
        public GizmoCap2DLookAndFeel LookAndFeel { get => default; }

        public GizmoCap2DLookAndFeel SharedLookAndFeel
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

        public GizmoCap2D(Gizmo gizmo, int handleId) : base(default(Gizmo), default(int)) { }

        public void RegisterTransformAsDragTarget(IGizmoDragSession dragSession) { }
        public void UnregisterTransformAsDragTarget(IGizmoDragSession dragSession) { }
        public void AlignTransformAxis(int axisIndex, AxisSign axisSign, Vector2 axis) { }
        public float GetRealQuadWidth() { return default; }
        public float GetRealQuadHeight() { return default; }
        public float GetRealCircleRadius() { return default; }
        public float GetRealArrowHeight() { return default; }
        public float GetRealArrowBaseRadius() { return default; }
        public void CapSlider2D(Vector2 sliderDirection, Vector2 sliderEndPt) { }
        public void CapSlider2DInvert(Vector2 sliderDirection, Vector2 sliderEndPt) { }
        public override void Render(Camera camera) { }
        public void Refresh() { }
        protected override void OnVisibilityStateChanged() { }
        protected override void OnHoverableStateChanged() { }
        private void OnGizmoPreUpdateBegin(Gizmo gizmo) { }
        private void OnTransformChanged(GizmoTransform transform, GizmoTransform.ChangeData changeData) { }
        private void OnGizmoPostEnabled(Gizmo gizmo) { }
    }
}
