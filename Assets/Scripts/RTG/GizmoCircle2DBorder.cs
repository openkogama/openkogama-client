using System;
using UnityEngine;

namespace RTG
{
    public class GizmoCircle2DBorder
    {
        private GizmoPlaneSlider2D _planeSlider;
        private GizmoHandle _targetHandle;
        private CircleShape2D _targetCircle;
        private bool _isVisible;
        private bool _isHoverable;
        private int _borderCircleIndex;
        private CircleShape2D _borderCircle;
        private GizmoCircle2DBorderControllerData _controllerData;
        private IGizmoCircle2DBorderController[] _controllers;

        public bool IsVisible => _isVisible;
        public bool IsHoverable => _isHoverable;

        public GizmoCircle2DBorder(GizmoPlaneSlider2D planeSlider, GizmoHandle targetHandle, CircleShape2D targetCircle) { }

        public void SetVisible(bool isVisible) { }

        public void SetHoverable(bool isHoverable)
        {
            _isHoverable = isHoverable;
            _targetHandle.Set2DShapeHoverable(_borderCircleIndex, isHoverable);
        }

        public void OnCircleShapeChanged() { }
        public void Render(Camera camera) { }
        private void OnGizmoPreUpdateBegin(Gizmo gizmo) { }
    }
}
