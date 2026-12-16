using System;
using UnityEngine;

namespace RTG
{
    public class GizmoDblAxisOffsetDrag3D : GizmoPlaneDrag3D
    {
        private float _accumSnapDrag0;
        private float _accumSnapDrag1;
        private WorkData _workData;

        public override GizmoDragChannel DragChannel => GizmoDragChannel.Offset;

        public struct WorkData
        {
            public Vector3 DragOrigin;
            public Vector3 Axis0;
            public Vector3 Axis1;
            public float SnapStep0;
            public float SnapStep1;
        }

        public GizmoDblAxisOffsetDrag3D() { }

        public void SetWorkData(WorkData workData) { }
        protected override Plane CalculateDragPlane() { return default; }
        protected override void CalculateDragValues() { }

        protected override void OnSessionEnd()
        {
            _accumSnapDrag0 = 0f;
        }
    }
}
