using System;
using UnityEngine;

namespace RTG
{
    public class GizmoTransformAxisMap3D
    {
        private Vector3 _freeAxis = Vector3.right;
        private AxisDescriptor _mappedAxisDesc = new AxisDescriptor(0, AxisSign.Positive);
        private GizmoTransform _transform;

        public AxisDescriptor MappedAxisDesc => _mappedAxisDesc;
        public int MappedAxisIndex => _mappedAxisDesc.Index;
        public AxisSign MappedAxisSign => _mappedAxisDesc.Sign;
        public bool IsMapped { get => default; }
        public Vector3 Axis { get => default; }
        public GizmoTransform Transform => _transform;

        public GizmoTransformAxisMap3D() { }

        public void Map(GizmoTransform transform, int axisIndex, AxisSign axisSign) { }

        public void Unmap()
        {
            _transform = null;
        }

        public void SetAxis(Vector3 axis) { }
        public void SetMappedAxis(Vector3 axis) { }
        public void SetFreeAxis(Vector3 axis) { }
    }
}
