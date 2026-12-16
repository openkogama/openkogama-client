using System;
using UnityEngine;

namespace RTG
{
    public class SphereShape3D : Shape3D
    {
        private float _radius = 1f;
        private Vector3 _center;
        private Quaternion _rotation = Quaternion.identity;
        private SphereEpsilon _epsilon;
        private WireRenderDescriptor _wireRenderDesc = new WireRenderDescriptor();

        public float Radius { get => default; set { } }
        public float WireRadius { get => default; }
        public Vector3 Center { get => default; set { } }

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

        public SphereEpsilon Epsilon { get => default; set { } }
        public float RadiusEps { get => default; set { } }
        public WireRenderDescriptor WireRenderDesc => _wireRenderDesc;
        public Vector3 CentralAxis { get => default; }
        public Vector3 Right { get => default; }
        public Vector3 Up { get => default; }
        public Vector3 Look { get => default; }
        public static Vector3 ModelRight { get => default; }
        public static Vector3 ModelUp { get => default; }
        public static Vector3 ModelLook { get => default; }
        public static Vector3 ModelCenter { get => default; }

        public enum WireRenderMode
        {
            Basic = 0,
            Detailed = 1
        }

        public class WireRenderDescriptor
        {
            private WireRenderMode _wireMode;
            private int _numDetailAxialRings = 20;
            private int _numDetailSliceRings = 20;
            private float _radiusAdd;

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
            public int NumDetailSliceRings { get => default; set { } }

            public float RadiusAdd
            {
                get
                {
                    return _radiusAdd;
                }
                set
                {
                    _radiusAdd = value;
                }
            }

            public WireRenderDescriptor() { }
        }

        public SphereShape3D() { }

        public override void RenderSolid() { }
        public override void RenderWire() { }
        public override bool Raycast(Ray ray, out float t) { t = default; return default; }
        public bool ContainsPoint(Vector3 point) { return default; }
        public override AABB GetAABB() { return default; }
    }
}
