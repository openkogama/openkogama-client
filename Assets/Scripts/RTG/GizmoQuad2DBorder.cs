using System;
using UnityEngine;

namespace RTG
{
    public class GizmoQuad2DBorder
    {
        private GizmoPlaneSlider2D _planeSlider;
        private GizmoHandle _targetHandle;
        private QuadShape2D _targetQuad;
        private bool _isVisible;
        private bool _isHoverable;
        private int _borderQuadIndex;
        private QuadShape2D _borderQuad;
        private GizmoQuad2DBorderControllerData _controllerData;
        private IGizmoQuad2DBorderController[] _controllers;

        public bool IsVisible => _isVisible;
        public bool IsHoverable => _isHoverable;

        public GizmoQuad2DBorder(GizmoPlaneSlider2D planeSlider, GizmoHandle targetHandle, QuadShape2D targetQuad) { }

        public void SetVisible(bool isVisible) { }

        public void SetHoverable(bool isHoverable)
        {
            _isHoverable = isHoverable;
            _targetHandle.Set2DShapeHoverable(_borderQuadIndex, isHoverable);
        }

        public void OnQuadShapeChanged() { }
        public void Render(Camera camera) { }
        private void OnGizmoPreUpdateBegin(Gizmo gizmo) { }
    }
}
