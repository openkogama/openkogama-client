using System;
using UnityEngine;

namespace RTG
{
    public class GizmoUniformScaleDrag3D : GizmoPlaneDrag3D
    {
        private WorkData _workData;
        private Vector3 _planeAxis0;
        private Vector3 _planeAxis1;
        private float _accumSnapDrag;
        private float _scale;
        private float _relativeScale = 1f;
        private float _totalScale = 1f;
        private Vector3 _scaleDragAxis;

        public override GizmoDragChannel DragChannel => GizmoDragChannel.Scale;
        public float TotalScale => _totalScale;
        public float RelativeScale => _relativeScale;

        public struct WorkData
        {
            public Vector3 CameraRight;
            public Vector3 CameraUp;
            public Vector3 DragOrigin;
            public float SnapStep;
        }

        public GizmoUniformScaleDrag3D() { }

        public void SetWorkData(WorkData workData) { }
        protected override Plane CalculateDragPlane() { return default; }
        protected override void CalculateDragValues() { }
        protected override void OnSessionEnd() { }
    }
}
