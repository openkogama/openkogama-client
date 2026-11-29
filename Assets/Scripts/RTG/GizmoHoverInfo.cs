using System;
using UnityEngine;

namespace RTG
{
    public struct GizmoHoverInfo
    {
        private bool _isHovered;
        private int _handleId;
        private GizmoDimension _handleDimension;
        private Vector3 _hoverPoint;

        public bool IsHovered { get => default; set { } }
        public int HandleId { get => default; set { } }
        public GizmoDimension HandleDimension { get => default; set { } }
        public Vector3 HoverPoint { get => default; set { } }

        public void Reset() { }
    }
}
