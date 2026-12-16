using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class CircleShape2D : Shape2D
    {
        private Vector2 _center;
        private float _radius = 1f;
        private float _rotationDegrees;
        private int _numBorderPoints = 100;
        private List<Vector2> _modelBorderPoints = new List<Vector2>();
        private bool _areModelBorderPointsDirty = true;
        private CircleEpsilon _epsilon;
        private Shape2DPtContainMode _ptContainMode;

        public Vector2 Center { get => default; set { } }
        public float Radius { get => default; set { } }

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
        public CircleEpsilon Epsilon { get => default; set { } }
        public float RadiusEps { get => default; set { } }
        public float WireEps { get => default; set { } }
        public int NumBorderPoints { get => default; set { } }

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

        public static Vector2 ModelRight { get => default; }
        public static Vector2 ModelUp { get => default; }
        public static Vector2 ModelCenter { get => default; }

        public CircleShape2D() { }

        public Vector2 GetExtentPoint(Shape2DExtentPoint extentPt) { return default; }
        public override void RenderBorder(Camera camera) { }
        public override void RenderArea(Camera camera) { }
        public override bool ContainsPoint(Vector2 point) { return default; }
        public List<Vector2> GetExtentPoints() { return default; }
        public override Rect GetEncapsulatingRect() { return default; }
        private void CalcModelBorderPoints() { }
    }
}
