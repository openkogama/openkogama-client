using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class CylTorusShape3D : Shape3D
    {
        private float _coreRadius = 1f;
        private float _hrzRadius = 1f;
        private float _vertRadius = 1f;
        private Vector3 _center;
        private Quaternion _rotation = Quaternion.identity;
        private TorusEpsilon _epsilon;

        public float CoreRadius { get => default; set { } }
        public float HrzRadius { get => default; set { } }
        public float VertRadius { get => default; set { } }
        public Vector3 Bottom { get => default; set { } }
        public Vector3 Top { get => default; set { } }
        public Vector3 Center { get => default; set { } }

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
        public TorusEpsilon Epsilon { get => default; set { } }
        public float CylHrzRadiusEps { get => default; set { } }
        public float CylVertRadiusEps { get => default; set { } }
        public static Vector3 ModelRight { get => default; }
        public static Vector3 ModelUp { get => default; }
        public static Vector3 ModelLook { get => default; }
        public static Vector3 ModelCenter { get => default; }

        public CylTorusShape3D() { }

        public override bool Raycast(Ray ray, out float t) { t = default; return default; }
        public override void RenderSolid() { }
        public override void RenderWire() { }
        public List<Vector3> GetHrzExtents() { return default; }
        public override AABB GetAABB() { return default; }
    }
}
