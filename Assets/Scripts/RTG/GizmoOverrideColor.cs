using System;
using UnityEngine;

namespace RTG
{
    public class GizmoOverrideColor
    {
        private bool _isActive;
        private Color _color;

        public bool IsActive { get => default; set { } }
        public Color Color { get => default; set { } }

        public GizmoOverrideColor() { }
    }
}
