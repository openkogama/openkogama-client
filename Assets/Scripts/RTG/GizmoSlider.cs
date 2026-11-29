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

        protected GizmoHandle Handle { get => default; }
        public Gizmo Gizmo { get => default; }
        public int HandleId { get => default; }
        public bool IsVisible { get => default; }
        public bool IsHoverable { get => default; }
        public bool IsHovered { get => default; }
        public Priority HoverPriority3D { get => default; }
        public Priority HoverPriority2D { get => default; }
        public Priority GenericHoverPriority { get => default; }

        public GizmoSlider(Gizmo gizmo, int handleId) { }

        public void SetVisible(bool isVisible) { }
        public void SetHoverable(bool isHoverable) { }
        public abstract void SetSnapEnabled(bool isEnabled);
        public abstract void Render(Camera camera);
        protected abstract void OnVisibilityStateChanged();
        protected abstract void OnHoverableStateChanged();
    }
}
