using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class ArcShape2D : Shape2D
    {
        private BorderRenderDescriptor _borderRenderDesc = new BorderRenderDescriptor();
        private Rect _rect;
        private bool _forceShortestArc;
        private float _radius;
        private Vector2 _origin;
        private Vector2 _startPoint;
        private Vector2 _endPoint;
        private List<Vector2> _borderPoints;
        private float _degreeAngleFromStart;
        private int _numBorderPoints = 100;
        private bool _areBorderPointsDirty = true;
        private ArcEpsilon _epsilon;

        public float Radius { get => default; set { } }

        public bool ForceShortestArc
        {
            get
            {
                return _forceShortestArc;
            }
            set
            {
                _forceShortestArc = value;
                CalculateEndPoint();
                _areBorderPointsDirty = true;
            }
        }

        public float DegreeAngleFromStart { get => default; set { } }
        public float AbsDegreeAngleFromStart { get => default; }
        public Vector2 Origin { get => default; set { } }
        public int NumBorderPoints { get => default; set { } }
        public Vector2 StartPoint { get => default; }
        public Vector2 EndPoint { get => default; }
        public ArcEpsilon Epsilon { get => default; set { } }
        public float AreaEps { get => default; set { } }
        public BorderRenderDescriptor BorderRenderDesc => _borderRenderDesc;

        public enum BorderRenderFlags
        {
            None = 0,
            ExtremitiesBorder = 1,
            ArcBorder = 2,
            All = 3
        }

        public class BorderRenderDescriptor
        {
            private BorderRenderFlags _borderFlags = BorderRenderFlags.All;

            public BorderRenderFlags BorderFlags
            {
                get
                {
                    return _borderFlags;
                }
                set
                {
                    _borderFlags = value;
                }
            }

            public BorderRenderDescriptor() { }
        }

        public ArcShape2D() { }

        public override void RenderArea(Camera camera) { }
        public override void RenderBorder(Camera camera) { }
        public void SetArcData(Vector2 startPoint, float radius) { }
        public override Rect GetEncapsulatingRect() { return default; }
        public override bool ContainsPoint(Vector2 point) { return default; }
        private void OnBorderPointsFoundDirty() { }
        private void CalculateEndPoint() { }
    }
}
