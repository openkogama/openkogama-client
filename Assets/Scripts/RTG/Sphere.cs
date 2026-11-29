using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public struct Sphere
    {
        private Vector3 _center;
        private float _radius;

        public Vector3 Center { get => default; set { } }
        public float Radius { get => default; set { } }

        public Sphere(Vector3 center, float radius) : this() { }
        public Sphere(AABB aabb) : this() { }
        public Sphere(IEnumerable<Vector3> pointCloud) : this() { }

        public bool ContainsPoint(Vector3 point) { return default; }
        public List<Vector3> GetRightUpExtents(Vector3 right, Vector3 up) { return default; }
        public void Encapsulate(Sphere sphere) { }
    }
}
