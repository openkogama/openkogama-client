using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public struct OBB
    {
        private Vector3 _size;
        private Vector3 _center;
        private Quaternion _rotation;
        private bool _isValid;

        public bool IsValid => _isValid;
        public Vector3 Center { get => default; set { } }
        public Vector3 Size { get => default; set { } }
        public Vector3 Extents { get => default; }

        public Quaternion Rotation
        {
            get
            {
                return _rotation;
            }
            set
            {
                _rotation = value;
            }
        }

        public Matrix4x4 RotationMatrix { get => default; }
        public Vector3 Right { get => default; }
        public Vector3 Up { get => default; }
        public Vector3 Look { get => default; }

        public OBB(Vector3 center, Vector3 size) : this() { }
        public OBB(Vector3 center, Vector3 size, Quaternion rotation) : this() { }
        public OBB(Vector3 center, Quaternion rotation) : this() { }
        public OBB(Quaternion rotation) : this() { }
        public OBB(Bounds bounds, Quaternion rotation) : this() { }
        public OBB(AABB aabb) : this() { }
        public OBB(AABB aabb, Quaternion rotation) : this() { }
        public OBB(AABB modelSpaceAABB, Transform worldTransform) : this() { }
        public OBB(OBB copy) : this() { }

        public static OBB GetInvalid() { return default; }
        public void Inflate(float amount) { }
        public Matrix4x4 GetUnitBoxTransform() { return default; }
        public List<Vector3> GetCornerPoints() { return default; }
        public List<Vector3> GetCenterAndCornerPoints() { return default; }
        public void Encapsulate(OBB otherOBB) { }
        public Vector3 GetPointFaceNormal(Vector3 pointOnFace) { return default; }
        public bool IntersectsOBB(OBB otherOBB) { return default; }
        public Vector3 GetClosestPoint(Vector3 point) { return default; }
        public bool IntersectsSphere(Sphere sphere) { return default; }
    }
}
