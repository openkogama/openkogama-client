using System;
using UnityEngine;

namespace RTG
{
    public struct GizmoDragInfo
    {
        private bool _isDragged;
        private int _handleId;
        private Vector3 _dragBeginPoint;
        private GizmoDragChannel _dragChannel;
        private GizmoDimension _handleDimension;
        private Vector3 _totalOffset;
        private Quaternion _totalRotation;
        private Vector3 _totalScale;
        private Vector3 _relativeOffset;
        private Quaternion _relativeRotation;
        private Vector3 _relativeScale;

        public bool IsDragged { get => default; set { } }
        public int HandleId { get => default; set { } }
        public Vector3 DragBeginPoint { get => default; set { } }
        public GizmoDragChannel DragChannel { get => default; set { } }
        public GizmoDimension HandleDimension { get => default; set { } }
        public Vector3 TotalOffset { get => default; set { } }
        public Quaternion TotalRotation { get => default; set { } }
        public Vector3 TotalScale { get => default; set { } }
        public Vector3 RelativeOffset { get => default; set { } }
        public Quaternion RelativeRotation { get => default; set { } }
        public Vector3 RelativeScale { get => default; set { } }

        public void Reset() { }
    }
}
