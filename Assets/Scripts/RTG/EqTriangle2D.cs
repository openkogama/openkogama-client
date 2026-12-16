using System;
using UnityEngine;

namespace RTG
{
    public class EqTriangle2D : Shape2D
    {
        private float _sideLength = 1f;
        private float _rotationDegrees;
        private TriangleEpsilon _epsilon;
        private Vector2[] _points = new Vector2[3];
        private Vector2 _centroid;
        private bool _arePointsDirty = true;

        public float SideLength { get => default; set { } }
        public Vector2 Centroid { get => default; set { } }
        public float Altitude { get => default; }
        public float CentroidAltitude { get => default; }

        public float RotationDegrees
        {
            get
            {
                return _rotationDegrees;
            }
            set
            {
                _rotationDegrees = value;
            }
        }

        public Quaternion Rotation { get => default; }
        public TriangleEpsilon Epsilon { get => default; set { } }
        public float AreaEps { get => default; set { } }
        public Vector2 Right { get => default; }
        public Vector2 Up { get => default; }
        public static Vector2 ModelRight { get => default; }
        public static Vector2 ModelUp { get => default; }
        public static Vector2 ModelCentroid { get => default; }

        public EqTriangle2D() { }

        public Vector2 GetPoint(EqTrianglePoint point) { return default; }
        public void SetPoint(EqTrianglePoint point, Vector2 pointValue) { }
        public Vector2 GetEdgeMidPoint(EqTriangleEdge edge) { return default; }
        public Vector2 GetEdge(EqTriangleEdge edge) { return default; }
        public override void RenderArea(Camera camera) { }
        public override void RenderBorder(Camera camera) { }
        public override bool ContainsPoint(Vector2 point) { return default; }
        public override Rect GetEncapsulatingRect() { return default; }
        private void OnPointsFoundDirty() { }
    }
}
