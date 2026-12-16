using System;
using UnityEngine;

namespace RTG
{
    public class GizmoCircle3DBorder
    {
        private GizmoPlaneSlider3D _planeSlider;
        private GizmoHandle _targetHandle;
        private CircleShape3D _targetCircle;
        private bool _isVisible;
        private bool _isHoverable;
        private int _borderCircleIndex;
        private int _borderTorusIndex;
        private int _borderCylTorusIndex;
        private CircleShape3D _borderCircle;
        private TorusShape3D _borderTorus;
        private CylTorusShape3D _borderCylTorus;
        private GizmoCircle3DBorderControllerData _controllerData;
        private IGizmoCircle3DBorderController[] _controllers;

        public bool IsVisible => _isVisible;
        public bool IsHoverable => _isHoverable;
        public Gizmo Gizmo => _targetHandle.Gizmo;

        public GizmoCircle3DBorder(GizmoPlaneSlider3D planeSlider, GizmoHandle targetHandle, CircleShape3D targetCircle) { }

        public void SetVisible(bool isVisible) { }

        public void SetHoverable(bool isHoverable)
        {
            _isHoverable = isHoverable;
            _targetHandle.Set3DShapeHoverable(_borderCircleIndex, isHoverable);
            _targetHandle.Set3DShapeHoverable(_borderTorusIndex, isHoverable);
            _targetHandle.Set3DShapeHoverable(_borderCylTorusIndex, isHoverable);
        }

        public float GetZoomFactor(Camera camera) { return default; }
        public float GetRealTorusThickness(float zoomFactor) { return default; }
        public float GetRealCylTorusWidth(float zoomFactor) { return default; }
        public float GetRealCylTorusHeight(float zoomFactor) { return default; }
        public void OnCircleShapeChanged() { }
        public void Render(Camera camera) { }
        private void OnGizmoPreUpdateBegin(Gizmo gizmo) { }
    }
}
