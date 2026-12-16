using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class PyramidShape3D : Shape3D
    {
        private Vector3 _baseCenter;
        private float _baseWidth = 1f;
        private float _baseDepth = 1f;
        private float _height = 1f;
        private Quaternion _rotation = Quaternion.identity;
        private PyramidEpsilon _epsilon;

        public Vector3 BaseCenter { get => default; set { } }
        public Vector3 Tip { get => default; set { } }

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

        public float BaseWidth { get => default; set { } }
        public float BaseDepth { get => default; set { } }
        public float Height { get => default; set { } }
        public PyramidEpsilon Epsilon { get => default; set { } }
        public float PtContainEps { get => default; set { } }
        public Vector3 CentralAxis { get => default; }
        public Vector3 Right { get => default; }
        public Vector3 Up { get => default; }
        public Vector3 Look { get => default; }
        public static Vector3 ModelRight { get => default; }
        public static Vector3 ModelUp { get => default; }
        public static Vector3 ModelLook { get => default; }
        public static Vector3 ModelBaseCenter { get => default; }

        public PyramidShape3D() { }

        public void PointTipAlongAxis(Vector3 axis) { }
        public override void RenderSolid() { }
        public override void RenderWire() { }
        public List<Vector3> GetBaseCornerPoints() { return default; }
        public override AABB GetAABB() { return default; }
        public override bool Raycast(Ray ray, out float t) { t = default; return default; }
        public bool ContainsPoint(Vector3 point) { return default; }
    }
}
