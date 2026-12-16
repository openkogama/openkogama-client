using System;
using UnityEngine;

namespace RTG
{
    public class QuadShape2D : Shape2D
    {
        private Vector2 _center;
        private Vector2 _size = Vector2.one;
        private float _rotationDegrees;
        private QuadEpsilon _epsilon;
        private Shape2DPtContainMode _ptContainMode;

        public float RotationDegrees { get => default; set { } }
        public Quaternion Rotation { get => default; }
        public Vector2 Center { get => default; set { } }
        public Vector2 Size { get => default; set { } }
        public Vector2 Extents { get => default; }
        public float Width { get => default; set { } }
        public float Height { get => default; set { } }
        public QuadEpsilon Epsilon { get => default; set { } }

        public Shape2DPtContainMode PtContainMode
        {
            get
            {
                return _ptContainMode;
            }
            set
            {
                _ptContainMode = value;
            }
        }

        public Vector2 SizeEps { get => default; set { } }
        public float WidthEps { get => default; set { } }
        public float HeightEps { get => default; set { } }
        public float WireEps { get => default; set { } }
        public Vector2 Right { get => default; }
        public Vector2 Up { get => default; }
        public static Vector2 ModelRight { get => default; }
        public static Vector2 ModelUp { get => default; }
        public static Vector2 ModelCenter { get => default; }

        public QuadShape2D() { }

        public Vector2 GetExtentPoint(Shape2DExtentPoint extentPt) { return default; }
        public void AlignWidth(Vector2 axis) { }
        public float GetSizeAlongDirection(Vector2 direction) { return default; }
        public override void RenderArea(Camera camera) { }
        public override void RenderBorder(Camera camera) { }
        public override bool ContainsPoint(Vector2 point) { return default; }
        public override Rect GetEncapsulatingRect() { return default; }
    }
}
