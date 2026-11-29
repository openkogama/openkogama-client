using System;
using UnityEngine;

namespace RTG
{
    public class GizmoHandleHoverData
    {
        private int _handleId;
        private Gizmo _gizmo;
        private GizmoDimension _handleDimension;
        private Ray _hoverRay;
        private Vector3 _hoverPoint;
        private float _hoverEnter3D;

        public int HandleId { get => default; }
        public Gizmo Gizmo { get => default; }
        public GizmoDimension HandleDimension { get => default; }
        public Ray HoverRay { get => default; }
        public Vector3 HoverPoint { get => default; }
        public float HoverEnter3D { get => default; }

        public GizmoHandleHoverData(Ray hoverRay, IGizmoHandle gizmoHandle, float hoverEnter3D) { }
        public GizmoHandleHoverData(Ray hoverRay, IGizmoHandle gizmoHandle, Vector2 hoverPt2D) { }
    }
}
