using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class CylinderShape3D : Shape3D
    {
        private Vector3 _baseCenter;
        private float _radius = 1f;
        private float _height = 1f;
        private Quaternion _rotation = Quaternion.identity;
        private CylinderEpsilon _epsilon;

        public Vector3 BaseCenter { get => default; set { } }
        public Vector3 TopCenter { get => default; set { } }
        public Vector3 Center { get => default; set { } }
        public float Radius { get => default; set { } }
        public float Height { get => default; set { } }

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

        public CylinderEpsilon Epsilon { get => default; set { } }
        public float RadiusEps { get => default; set { } }
        public float VertEps { get => default; set { } }
        public Vector3 CentralAxis { get => default; }
        public Vector3 Right { get => default; }
        public Vector3 Up { get => default; }
        public Vector3 Look { get => default; }
        public static Vector3 ModelRight { get => default; }
        public static Vector3 ModelUp { get => default; }
        public static Vector3 ModelLook { get => default; }
        public static Vector3 ModelBaseCenter { get => default; }

        public CylinderShape3D() { }

        public void AlignCentralAxis(Vector3 axis) { }
        public override void RenderSolid() { }
        public override void RenderWire() { }
        public override bool Raycast(Ray ray, out float t) { t = default; return default; }
        public bool ContainsPoint(Vector3 point) { return default; }
        public List<Vector3> GetBottomCapExtentPoints() { return default; }
        public List<Vector3> GetTopCapExtentPoints() { return default; }
        public AABB GetModelAABB() { return default; }
        public override AABB GetAABB() { return default; }
    }
}
