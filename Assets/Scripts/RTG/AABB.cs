using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public struct AABB
    {
        private Vector3 _size;
        private Vector3 _center;
        private bool _isValid;

        public bool IsValid { get => default; }
        public Vector3 Center { get => default; set { } }
        public Vector3 Size { get => default; set { } }
        public Vector3 Extents { get => default; }
        public Vector3 Min { get => default; set { } }
        public Vector3 Max { get => default; set { } }

        public AABB(Vector3 center, Vector3 size) : this() { }
        public AABB(Bounds bounds) : this() { }
        public AABB(IEnumerable<Vector3> pointCloud) : this() { }
        public AABB(IEnumerable<Vector2> pointCloud) : this() { }

        public static AABB GetInvalid() { return default; }
        public void Inflate(float amount) { }
        public void Inflate(Vector3 amount) { }
        public void Encapsulate(Vector3 point) { }
        public void Encapsulate(IEnumerable<Vector3> points) { }
        public void Encapsulate(AABB aabb) { }
        public void Transform(Matrix4x4 transformMatrix) { }
        public bool ContainsPoint(Vector3 point) { return default; }
        public List<Vector3> GetCornerPoints() { return default; }
        public List<Vector3> GetCenterAndCornerPoints() { return default; }
        public List<Vector2> GetScreenCornerPoints(Camera camera) { return default; }
        public List<Vector2> GetScreenCenterAndCornerPoints(Camera camera) { return default; }
        public Rect GetScreenRectangle(Camera camera) { return default; }
        public Matrix4x4 GetUnitBoxTransform() { return default; }
        public Bounds ToBounds() { return default; }
        private void RecalculateCenterAndSize(Vector3 min, Vector3 max) { }
    }
}
