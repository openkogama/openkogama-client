using System;
using UnityEngine;

namespace RTG
{
    public class ConeShape2D : Shape2D
    {
        private Vector2 _baseCenter;
        private float _rotationDegrees;
        private float _baseRadius = 15f;
        private float _height = 15f;

        public Vector2 BaseCenter { get => default; set { } }
        public Vector2 BaseLeft { get => default; set { } }
        public Vector2 BaseRight { get => default; set { } }
        public Vector2 Tip { get => default; set { } }
        public float BaseRadius { get => default; set { } }
        public float Height { get => default; set { } }
        public float RotationDegrees { get => default; set { } }
        public Quaternion Rotation { get => default; }
        public Vector2 CentralAxis { get => default; }
        public Vector2 Right { get => default; }
        public Vector2 Up { get => default; }
        public static Vector2 ModelRight { get => default; }
        public static Vector2 ModelUp { get => default; }
        public static Vector2 ModelBaseCenter { get => default; }

        public ConeShape2D() { }

        public override void RenderArea(Camera camera) { }
        public override void RenderBorder(Camera camera) { }
        public override bool ContainsPoint(Vector2 point) { return default; }
        public override Rect GetEncapsulatingRect() { return default; }
    }
}
