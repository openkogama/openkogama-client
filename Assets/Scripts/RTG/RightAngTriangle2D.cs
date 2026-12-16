using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class RightAngTriangle2D : Shape2D
    {
        private Vector2 _rightAngleCorner;
        private float _XLength = 1f;
        private float _YLength = 1f;
        private float _rotationDegrees;
        private TriangleEpsilon _epsilon;

        public Vector2 RightAngleCorner { get => default; set { } }
        public float XLength { get => default; set { } }
        public float YLength { get => default; set { } }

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

        public Vector2 Right { get => default; }
        public Vector2 Up { get => default; }
        public TriangleEpsilon Epsilon { get => default; set { } }
        public float AreaEps { get => default; set { } }
        public static Vector2 ModelRight { get => default; }
        public static Vector2 ModelUp { get => default; }
        public static Vector2 ModelRightAngleCorner { get => default; }

        public RightAngTriangle2D() { }

        public override void RenderArea(Camera camera) { }
        public override void RenderBorder(Camera camera) { }
        public List<Vector2> GetPoints() { return default; }
        public override bool ContainsPoint(Vector2 point) { return default; }
        public override Rect GetEncapsulatingRect() { return default; }
    }
}
