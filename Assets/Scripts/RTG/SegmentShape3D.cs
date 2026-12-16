using System;
using UnityEngine;

namespace RTG
{
    public class SegmentShape3D : Shape3D
    {
        private Vector3 _startPoint;
        private Vector3 _endPoint = Vector3.right;
        private Vector3 _direction = Vector3.right;
        private float _length = 1f;
        private SegmentEpsilon _epsilon;

        public float Length { get => default; set { } }
        public Vector3 StartPoint { get => default; set { } }
        public Vector3 EndPoint { get => default; set { } }
        public Vector3 Direction { get => default; set { } }
        public SegmentEpsilon Epsilon { get => default; set { } }
        public float RaycastEps { get => default; set { } }
        public float PtOnSegmentEps { get => default; set { } }

        public SegmentShape3D() { }

        public void SetEndPtFromStart(Vector3 dirDromStart, float offset) { }
        public override void RenderSolid() { }
        public override void RenderWire() { }
        public override bool Raycast(Ray ray, out float t) { t = default; return default; }
        public override AABB GetAABB() { return default; }
    }
}
