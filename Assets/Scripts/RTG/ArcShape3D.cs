using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class ArcShape3D : Shape3D
    {
        private WireRenderDescriptor _wireRenderDesc = new WireRenderDescriptor();
        private Vector3 _startPoint;
        private Vector3 _endPoint;
        private Vector3 _origin;
        private Plane _plane;
        private float _radius;
        private AABB _aabb;
        private float _degreeAngleFromStart;
        private bool _forceShortestArc;
        private List<Vector3> _borderPoints;
        private int _numBorderPoints = 100;
        private bool _areBorderPointsDirty = true;
        private ArcEpsilon _epsilon;
        private Shape3DRaycastMode _raycastMode;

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
        public int NumBorderPoints { get => default; set { } }
        public Vector3 Origin { get => default; set { } }
        public Vector3 StartPoint { get => default; }
        public Vector3 EndPoint { get => default; }
        public Plane Plane { get => default; }
        public Vector3 Normal { get => default; }
        public ArcEpsilon Epsilon { get => default; set { } }
        public float AreaEps { get => default; set { } }
        public float ExtrudeEps { get => default; set { } }
        public float WireEps { get => default; set { } }
        public WireRenderDescriptor WireRenderDesc => _wireRenderDesc;

        public Shape3DRaycastMode RaycastMode
        {
            get
            {
                return _raycastMode;
            }
            set
            {
                _raycastMode = value;
            }
        }

        public enum WireRenderFlags
        {
            None = 0,
            ExtremitiesBorder = 1,
            ArcBorder = 2,
            All = 3
        }

        public class WireRenderDescriptor
        {
            private WireRenderFlags _wireFlags = WireRenderFlags.All;

            public WireRenderFlags WireFlags
            {
                get
                {
                    return _wireFlags;
                }
                set
                {
                    _wireFlags = value;
                }
            }

            public WireRenderDescriptor() { }
        }

        public ArcShape3D() { }

        public override void RenderSolid() { }
        public override void RenderWire() { }
        public void SetArcData(Plane plane, Vector3 origin, Vector3 startPoint, float radius) { }
        public override bool Raycast(Ray ray, out float t) { t = default; return default; }
        public override bool RaycastWire(Ray ray, out float t) { t = default; return default; }
        public bool ContainsPoint(Vector3 point, bool checkOnPlane) { return default; }
        public override AABB GetAABB() { return default; }
        private void OnBorderPointsFoundDirty() { }
        private void CalculateEndPoint() { }
    }
}
