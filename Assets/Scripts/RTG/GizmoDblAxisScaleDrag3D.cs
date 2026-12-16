using System;
using UnityEngine;

namespace RTG
{
    public class GizmoDblAxisScaleDrag3D : GizmoPlaneDrag3D
    {
        private WorkData _workData;
        private float _accumSnapDrag0;
        private float _accumSnapDrag1;
        private float _scale0;
        private float _scale1;
        private float _relativeScale0 = 1f;
        private float _relativeScale1 = 1f;
        private float _totalScale0 = 1f;
        private float _totalScale1 = 1f;
        private Vector3 _scaleDragAxis;

        public override GizmoDragChannel DragChannel => GizmoDragChannel.Scale;
        public int AxisIndex0 { get => default; }
        public int AxisIndex1 { get => default; }
        public float RelativeScale0 => _relativeScale0;
        public float RelativeScale1 => _relativeScale1;
        public float TotalScale0 => _totalScale0;
        public float TotalScale1 => _totalScale1;

        public struct WorkData
        {
            public int AxisIndex0;
            public int AxisIndex1;
            public Vector3 DragOrigin;
            public Vector3 Axis0;
            public Vector3 Axis1;
            public float SnapStep;
        }

        public GizmoDblAxisScaleDrag3D() { }

        public void SetWorkData(WorkData workData) { }
        protected override Plane CalculateDragPlane() { return default; }
        protected override void CalculateDragValues() { }
        protected override void OnSessionEnd() { }
    }
}
