using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class ConeShape3D : Shape3D
    {
        private WireRenderDescriptor _wireRenderDesc = new WireRenderDescriptor();
        private Vector3 _baseCenter;
        private Quaternion _rotation = Quaternion.identity;
        private float _baseRadius = 1f;
        private float _height = 1f;
        private ConeEpsilon _epsilon;

        public Vector3 BaseCenter { get => default; set { } }
        public Vector3 Tip { get => default; set { } }
        public float BaseRadius { get => default; set { } }
        public float Height { get => default; set { } }

        public Quaternion Rotation
        {
            get
            {
                return _rotation;
            }
            set
            {
                _rotation = value;
            }
        }

        public Vector3 CentralAxis { get => default; }
        public Vector3 Right { get => default; }
        public Vector3 Up { get => default; }
        public Vector3 Look { get => default; }
        public ConeEpsilon Epsilon { get => default; set { } }
        public float HrzEps { get => default; set { } }
        public float VertEps { get => default; set { } }
        public WireRenderDescriptor WireRenderDesc => _wireRenderDesc;
        public static Vector3 ModelRight { get => default; }
        public static Vector3 ModelUp { get => default; }
        public static Vector3 ModelLook { get => default; }
        public static Vector3 ModelBaseCenter { get => default; }

        public enum WireRenderMode
        {
            Basic = 0,
            Detailed = 1
        }

        public class WireRenderDescriptor
        {
            private WireRenderMode _wireMode;
            private int _numDetailAxialRings = 20;
            private int _numDetailAxialSegments = 20;

            public WireRenderMode WireMode
            {
                get
                {
                    return _wireMode;
                }
                set
                {
                    _wireMode = value;
                }
            }

            public int NumDetailAxialRings { get => default; set { } }
            public int NumDetailAxialSegments { get => default; set { } }

            public WireRenderDescriptor() { }
        }

        public ConeShape3D() { }

        public void AlignTip(Vector3 axis) { }
        public override void RenderSolid() { }
        public override void RenderWire() { }
        public override bool Raycast(Ray ray, out float t) { t = default; return default; }
        public bool ContainsPoint(Vector3 point) { return default; }
        public List<Vector3> GetBaseExtents() { return default; }
        public override AABB GetAABB() { return default; }
    }
}
