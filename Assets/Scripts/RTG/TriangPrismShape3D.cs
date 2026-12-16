using System;
using UnityEngine;

namespace RTG
{
    public class TriangPrismShape3D : Shape3D
    {
        private Vector3 _baseCenter;
        private float _width = 1f;
        private float _height = 1f;
        private float _depth = 1f;
        private Quaternion _rotation = Quaternion.identity;
        private PrismEpsilon _epsilon;

        public Vector3 BaseCenter { get => default; set { } }
        public Vector3 TopCenter { get => default; set { } }
        public Vector3 FrontCenter { get => default; set { } }
        public Vector3 Center { get => default; set { } }
        public Vector3 MidTip { get => default; set { } }
        public float Width { get => default; set { } }
        public float Height { get => default; set { } }
        public float Depth { get => default; set { } }
        public PrismEpsilon Epsilon { get => default; set { } }
        public float PtContainEps { get => default; set { } }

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

        public Vector3 CentralAxis { get => default; }
        public Vector3 Right { get => default; }
        public Vector3 Up { get => default; }
        public Vector3 Look { get => default; }
        public static Vector3 ModelRight { get => default; }
        public static Vector3 ModelUp { get => default; }
        public static Vector3 ModelLook { get => default; }
        public static Vector3 ModelBaseCenter { get => default; }

        public TriangPrismShape3D() { }

        public void AlignWidth(Vector3 axis) { }
        public void AlignHeight(Vector3 axis) { }
        public void AlignDepth(Vector3 axis) { }
        public override void RenderSolid() { }
        public override void RenderWire() { }
        public void MakeEquilateral(float sideLength) { }
        public override bool Raycast(Ray ray, out float t) { t = default; return default; }
        public bool ContainsPoint(Vector3 point) { return default; }
        public override AABB GetAABB() { return default; }
    }
}
