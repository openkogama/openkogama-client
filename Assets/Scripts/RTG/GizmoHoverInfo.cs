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

        public bool IsHovered
        {
            get
            {
                return _isHovered;
            }
            set
            {
                _isHovered = value;
            }
        }

        public int HandleId
        {
            get
            {
                return _handleId;
            }
            set
            {
                _handleId = value;
            }
        }

        public GizmoDimension HandleDimension
        {
            get
            {
                return _handleDimension;
            }
            set
            {
                _handleDimension = value;
            }
        }

        public Vector3 HoverPoint { get => default; set { } }

        public void Reset() { }
    }
}
