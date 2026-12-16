using System;
using UnityEngine;

namespace RTG
{
    public class SegmentShape2D : Shape2D
    {
        private Vector2 _startPoint;
        private Vector2 _endPoint = Vector2.right;
        private Vector2 _direction = Vector2.right;
        private float _length = 1f;
        private SegmentEpsilon _epsilon;

        public float Length { get => default; set { } }
        public Vector2 StartPoint { get => default; set { } }
        public Vector2 EndPoint { get => default; set { } }
        public Vector2 Direction { get => default; set { } }
        public SegmentEpsilon Epsilon { get => default; set { } }
        public float RaycastEps { get => default; set { } }
        public float PtOnSegmentEps { get => default; set { } }

        public SegmentShape2D() { }

        public void SetEndPtFromStart(Vector2 dirDromStart, float offset) { }
        public override void RenderBorder(Camera camera) { }
        public override void RenderArea(Camera camera) { }
        public override bool ContainsPoint(Vector2 point) { return default; }
        public override Rect GetEncapsulatingRect() { return default; }
    }
}
