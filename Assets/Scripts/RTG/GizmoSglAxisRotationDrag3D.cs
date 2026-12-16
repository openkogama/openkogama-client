using System;
using UnityEngine;

namespace RTG
{
    public class GizmoSglAxisRotationDrag3D : GizmoScreenDrag
    {
        private float _accumSnapDrag;
        private Plane _rotationPlane;
        private Vector3 _screenDragCircleTangent;
        private WorkData _workData;
        private bool _adjustRotationForAbsSnap;
        private float _relativeRotation;
        private float _totalRotation;

        public override GizmoDragChannel DragChannel => GizmoDragChannel.Rotation;
        public float RelativeRotation => _relativeRotation;
        public float TotalRotation => _totalRotation;
        public Plane RotationPlane { get => default; }

        public struct WorkData
        {
            public Vector3 RotationPlanePos;
            public Vector3 Axis;
            public GizmoSnapMode SnapMode;
            public float SnapStep;
        }

        public GizmoSglAxisRotationDrag3D() { }

        public void SetWorkData(WorkData workData) { }
        protected override void CalculateDragValues() { }
        protected override void OnSessionBegin() { }
        protected override void OnSessionEnd() { }
    }
}
