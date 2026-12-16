using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class CircleShape3D : Shape3D
    {
        private Vector3 _center;
        private float _radius = 1f;
        private Quaternion _rotation = Quaternion.identity;
        private CircleEpsilon _epsilon;
        private Shape3DRaycastMode _raycastMode;

        public Vector3 Center { get => default; set { } }
        public float Radius { get => default; set { } }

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

        public Vector3 Right { get => default; }
        public Vector3 Up { get => default; }
        public Vector3 Look { get => default; }
        public Vector3 Normal { get => default; }
        public CircleEpsilon Epsilon { get => default; set { } }
        public float RadiusEps { get => default; set { } }
        public float ExtrudeEps { get => default; set { } }
        public float WireEps { get => default; set { } }

        public Shape3DRaycastMode RaycastMode
        {
            get
            {
                return _raycastMode;
            }
            set
            {
                _raycastMode = value;
            }
        }

        public static Vector3 ModelRight { get => default; }
        public static Vector3 ModelUp { get => default; }
        public static Vector3 ModelLook { get => default; }
        public static Vector3 ModelCenter { get => default; }
        public static Vector3 ModelNormal { get => default; }

        public CircleShape3D() { }

        public void AlignNormal(Vector3 axis) { }
        public void AlignRight(Vector3 axis) { }
        public void AlignUp(Vector3 axis) { }
        public override void RenderSolid() { }
        public override void RenderWire() { }
        public override bool Raycast(Ray ray, out float t) { t = default; return default; }
        public override bool RaycastWire(Ray ray, out float t) { t = default; return default; }
        public bool ContainsPoint(Vector3 point, bool checkOnPlane) { return default; }
        public List<Vector3> GetExtentPoints() { return default; }
        public override AABB GetAABB() { return default; }
    }
}
