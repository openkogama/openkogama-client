using System;
using UnityEngine;

namespace RTG
{
    public class GizmoTransformAxisMap3D
    {
        private Vector3 _freeAxis;
        private AxisDescriptor _mappedAxisDesc;
        private GizmoTransform _transform;

        public AxisDescriptor MappedAxisDesc { get => default; }
        public int MappedAxisIndex { get => default; }
        public AxisSign MappedAxisSign { get => default; }
        public bool IsMapped { get => default; }
        public Vector3 Axis { get => default; }
        public GizmoTransform Transform { get => default; }

        public GizmoTransformAxisMap3D() { }

        public void Map(GizmoTransform transform, int axisIndex, AxisSign axisSign) { }
        public void Unmap() { }
        public void SetAxis(Vector3 axis) { }
        public void SetMappedAxis(Vector3 axis) { }
        public void SetFreeAxis(Vector3 axis) { }
    }
}
