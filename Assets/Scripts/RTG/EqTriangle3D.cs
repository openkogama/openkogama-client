using System;
using UnityEngine;

namespace RTG
{
    public class EqTriangle3D : Shape3D
    {
        private float _sideLength = 1f;
        private Quaternion _rotation = Quaternion.identity;
        private TriangleEpsilon _epsilon;
        private Vector3[] _points = new Vector3[3];
        private Vector3 _centroid;
        private bool _arePointsDirty = true;

        public float SideLength { get => default; set { } }
        public Vector3 Centroid { get => default; set { } }
        public float Altitude { get => default; }
        public float CentroidAltitude { get => default; }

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

        public TriangleEpsilon Epsilon { get => default; set { } }
        public float AreaEps { get => default; set { } }
        public float ExtrudeEps { get => default; set { } }
        public float WireEps { get => default; set { } }
        public Vector3 Normal { get => default; }
        public Vector3 Right { get => default; }
        public Vector3 Up { get => default; }
        public Vector3 Look { get => default; }
        public static Vector3 ModelRight { get => default; }
        public static Vector3 ModelUp { get => default; }
        public static Vector3 ModelLook { get => default; }
        public static Vector3 ModelCentroid { get => default; }

        public EqTriangle3D() { }

        public void AlignNormal(Vector3 axis) { }
        public void AlignRight(Vector3 axis) { }
        public void AlignUp(Vector3 axis) { }
        public Vector3 GetPoint(EqTrianglePoint point) { return default; }
        public void SetPoint(EqTrianglePoint point, Vector3 pointValue) { }
        public Vector3 GetEdgeMidPoint(EqTriangleEdge edge) { return default; }
        public Vector3 GetEdge(EqTriangleEdge edge) { return default; }
        public override void RenderSolid() { }
        public override void RenderWire() { }
        public override bool Raycast(Ray ray, out float t) { t = default; return default; }
        public override bool RaycastWire(Ray ray, out float t) { t = default; return default; }
        public override AABB GetAABB() { return default; }
        private void OnPointsFoundDirty() { }
    }
}
