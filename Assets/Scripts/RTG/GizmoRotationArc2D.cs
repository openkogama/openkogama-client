using System;
using UnityEngine;

namespace RTG
{
    public class GizmoRotationArc2D
    {
        private ArcShape2D _arc = new ArcShape2D();
        private ArcType _type;
        private PolygonShape2D _projectionPoly;
        private int _numProjectedPoints = 100;

        public float RotationAngle { get => default; set { } }

        public ArcType Type
        {
            get
            {
                return _type;
            }
            set
            {
                _type = value;
            }
        }

        public PolygonShape2D ProjectionPoly
        {
            get
            {
                return _projectionPoly;
            }
            set
            {
                _projectionPoly = value;
            }
        }

        public int NumProjectedPoints { get => default; set { } }

        public enum ArcType
        {
            Standard = 0,
            PolyProjected = 1
        }

        public GizmoRotationArc2D() { }

        public void SetArcData(Vector2 arcOrigin, Vector2 arcStart, float radius) { }
        public void Render(GizmoRotationArc2DLookAndFeel lookAndFeel, Camera camera) { }
    }
}
