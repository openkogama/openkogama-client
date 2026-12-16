using System;
using UnityEngine;

namespace RTG
{
    public class GizmoSglAxisScaleDrag3D : GizmoPlaneDrag3D
    {
        private float _accumSnapDrag;
        private WorkData _workData;
        private float _scale;
        private float _relativeScale = 1f;
        private float _totalScale = 1f;

        public override GizmoDragChannel DragChannel => GizmoDragChannel.Scale;
        public int AxisIndex { get => default; }
        public float RelativeScale => _relativeScale;
        public float TotalScale => _totalScale;

        public struct WorkData
        {
            public int AxisIndex;
            public Vector3 DragOrigin;
            public Vector3 Axis;
            public float SnapStep;
            public float EntityScale;
        }

        public GizmoSglAxisScaleDrag3D() { }

        public void SetWorkData(WorkData workData) { }
        protected override Plane CalculateDragPlane() { return default; }
        protected override void CalculateDragValues() { }
        protected override void OnSessionEnd() { }
    }
}
