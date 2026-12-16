using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class RightAngTriangle3D : Shape3D
    {
        private Vector3 _rightAngleCorner;
        private float _XLength = 1f;
        private float _YLength = 1f;
        private AxisSign _XLengthSign;
        private AxisSign _YLengthSign;
        private Quaternion _rotation = Quaternion.identity;
        private TriangleEpsilon _epsilon;
        private Shape3DRaycastMode _raycastMode;

        public Vector3 RightAngleCorner { get => default; set { } }
        public float XLength { get => default; set { } }
        public float YLength { get => default; set { } }
        public float RealXLength { get => default; }
        public float RealYLength { get => default; }

        public AxisSign XLengthSign
        {
            get
            {
                return _XLengthSign;
            }
            set
            {
                _XLengthSign = value;
            }
        }

        public AxisSign YLengthSign
        {
            get
            {
                return _YLengthSign;
            }
            set
            {
                _YLengthSign = value;
            }
        }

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
        public Plane Plane { get => default; }
        public TriangleEpsilon Epsilon { get => default; set { } }
        public float AreaEps { get => default; set { } }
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
        public static Vector3 ModelRightAngleCorner { get => default; }
        public static Vector3 ModelNormal { get => default; }

        public RightAngTriangle3D() { }

        public void AlignNormal(Vector3 axis) { }
        public void AlignRight(Vector3 axis) { }
        public void AlignUp(Vector3 axis) { }
        public override bool Raycast(Ray ray, out float t) { t = default; return default; }
        public override bool RaycastWire(Ray ray, out float t) { t = default; return default; }
        public override void RenderSolid() { }
        public override void RenderWire() { }
        public List<Vector3> GetPoints() { return default; }
        public override AABB GetAABB() { return default; }
        public bool ContainsPoint(Vector3 point, bool checkOnPlane) { return default; }
    }
}
