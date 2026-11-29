using System;

namespace RTG
{
    public class GizmoHandleShape3D
    {
        private bool _isVisible;
        private bool _isHoverable;
        private Shape3D _shape;

        public Shape3D Shape { get => default; }
        public bool IsVisible { get => default; set { } }
        public bool IsHoverable { get => default; set { } }

        public GizmoHandleShape3D(Shape3D shape) { }
    }
}
