using System;

namespace RTG
{
    public class GizmoHandleShape2D
    {
        private bool _isVisible;
        private bool _isHoverable;
        private Shape2D _shape;

        public Shape2D Shape { get => default; }
        public bool IsVisible { get => default; set { } }
        public bool IsHoverable { get => default; set { } }

        public GizmoHandleShape2D(Shape2D shape) { }
    }
}
