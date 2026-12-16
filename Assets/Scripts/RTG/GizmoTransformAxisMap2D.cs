using System;
using UnityEngine;

namespace RTG
{
    public class GizmoTransformAxisMap2D
    {
        private Vector2 _freeAxis = Vector2.right;
        private AxisDescriptor _mappedAxisDesc = new AxisDescriptor(0, AxisSign.Positive);
        private GizmoTransform _transform;

        public AxisDescriptor MappedAxisDesc => _mappedAxisDesc;
        public int MappedAxisIndex => _mappedAxisDesc.Index;
        public AxisSign MappedAxisSign => _mappedAxisDesc.Sign;
        public bool IsMapped { get => default; }
        public Vector2 Axis { get => default; }
        public GizmoTransform Transform => _transform;

        public GizmoTransformAxisMap2D() { }

        public void Map(GizmoTransform transform, int axisIndex, AxisSign axisSign) { }

        public void Unmap()
        {
            _transform = null;
        }

        public void SetAxis(Vector2 axis) { }
        public void SetMappedAxis(Vector2 axis) { }
        public void SetFreeAxis(Vector2 axis) { }
    }
}
