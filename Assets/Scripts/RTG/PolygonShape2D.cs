using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class PolygonShape2D : Shape2D
    {
        private Rect _rect;
        private bool _isRectDirty = true;
        private bool _isClosed;
        private List<Vector2> _cwPolyPoints = new List<Vector2>();
        private List<Vector2> _thickCwBorderPoints = new List<Vector2>();
        private bool _isThickBorderDirty = true;
        private PolygonEpsilon _epsilon;
        private Shape2DPtContainMode _ptContainMode;
        private BorderRenderDescriptor _borderRenderDesc = new BorderRenderDescriptor();

        public int NumPoints { get => default; }
        public PolygonEpsilon Epsilon { get => default; set { } }
        public float AreaEps { get => default; set { } }
        public float WireEps { get => default; set { } }
        public float ThickWireEps { get => default; set { } }
        public bool IsClosed => _isClosed;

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

        public BorderRenderDescriptor BorderRenderDesc => _borderRenderDesc;

        public enum ThickBorderFillMode
        {
            Filled = 0,
            Border = 1
        }

        public class BorderRenderDescriptor
        {
            private Shape2DBorderType _borderType;
            private float _thickness = 5f;
            private Shape2DBorderDirection _direction = Shape2DBorderDirection.Outward;
            private ThickBorderFillMode _fillMode;

            public Shape2DBorderType BorderType
            {
                get
                {
                    return _borderType;
                }
                set
                {
                    _borderType = value;
                }
            }

            public float Thickness { get => default; set { } }

            public Shape2DBorderDirection Direction
            {
                get
                {
                    return _direction;
                }
                set
                {
                    _direction = value;
                }
            }

            public ThickBorderFillMode FillMode
            {
                get
                {
                    return _fillMode;
                }
                set
                {
                    _fillMode = value;
                }
            }

            public BorderRenderDescriptor() { }
        }

        public PolygonShape2D() { }

        public Vector2 GetExtentPoint(Shape2DExtentPoint extentPt) { return default; }
        public override void RenderArea(Camera camera) { }
        public override void RenderBorder(Camera camera) { }
        public List<Vector2> GetPoints() { return default; }
        public override Rect GetEncapsulatingRect() { return default; }
        public void CopyPoints(PolygonShape2D sourcePoly) { }
        public void SetClockwisePoints(List<Vector2> cwBorderPoints, bool isClosed) { }
        public void MakeSphereBorder(Vector3 sphereCenter, float sphereRadius, int numPoints, Camera camera) { }
        public override bool ContainsPoint(Vector2 point) { return default; }
        private void CalculateRect() { }
        private void CalculateThickBorderPoints() { }
    }
}
