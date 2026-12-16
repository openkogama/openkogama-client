using System;
using UnityEngine;

namespace RTG
{
    public abstract class GizmoSlider : IGizmoSlider
    {
        private GizmoHandle _handle;
        private Gizmo _gizmo;
        private bool _isVisible;
        private bool _isHoverable;

        protected GizmoHandle Handle => _handle;
        public Gizmo Gizmo => _gizmo;
        public int HandleId => _handle.Id;
        public bool IsVisible => _isVisible;
        public bool IsHoverable => _isHoverable;
        public bool IsHovered { get => default; }
        public Priority HoverPriority3D => _handle.HoverPriority3D;
        public Priority HoverPriority2D => _handle.HoverPriority2D;
        public Priority GenericHoverPriority => _handle.GenericHoverPriority;

        public GizmoSlider(Gizmo gizmo, int handleId) { }

        public void SetVisible(bool isVisible) { }
        public void SetHoverable(bool isHoverable) { }
        public abstract void SetSnapEnabled(bool isEnabled);
        public abstract void Render(Camera camera);
        protected abstract void OnVisibilityStateChanged();
        protected abstract void OnHoverableStateChanged();
    }
}
