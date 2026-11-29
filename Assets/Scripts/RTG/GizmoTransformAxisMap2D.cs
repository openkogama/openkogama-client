using System;
using UnityEngine;

namespace RTG
{
    public class GizmoTransformAxisMap2D
    {
        private Vector2 _freeAxis;
        private AxisDescriptor _mappedAxisDesc;
        private GizmoTransform _transform;

        public AxisDescriptor MappedAxisDesc { get => default; }
        public int MappedAxisIndex { get => default; }
        public AxisSign MappedAxisSign { get => default; }
        public bool IsMapped { get => default; }
        public Vector2 Axis { get => default; }
        public GizmoTransform Transform { get => default; }

        public GizmoTransformAxisMap2D() { }

        public void Map(GizmoTransform transform, int axisIndex, AxisSign axisSign) { }
        public void Unmap() { }
        public void SetAxis(Vector2 axis) { }
        public void SetMappedAxis(Vector2 axis) { }
        public void SetFreeAxis(Vector2 axis) { }
    }
}
