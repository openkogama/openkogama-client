using System;
using UnityEngine;

namespace RTG
{
    public class GizmoSglAxisOffsetDrag3D : GizmoPlaneDrag3D
    {
        private float _accumSnapDrag;
        private WorkData _workData;

        public Vector3 Axis { get => default; }
        public override GizmoDragChannel DragChannel => GizmoDragChannel.Offset;

        public struct WorkData
        {
            public Vector3 DragOrigin;
            public Vector3 Axis;
            public float SnapStep;
        }

        public GizmoSglAxisOffsetDrag3D() { }

        public void SetWorkData(WorkData workData) { }
        protected override Plane CalculateDragPlane() { return default; }
        protected override void CalculateDragValues() { }

        protected override void OnSessionEnd()
        {
            _accumSnapDrag = 0f;
        }
    }
}
