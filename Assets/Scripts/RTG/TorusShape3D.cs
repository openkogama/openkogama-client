using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class TorusShape3D : Shape3D
    {
        private float _coreRadius;
        private float _tubeRadius;
        private Vector3 _center;
        private Quaternion _rotation;
        private TorusEpsilon _epsilon;
        private WireRenderDescriptor _wireRenderDesc;

        public float CoreRadius { get => default; set { } }
        public float TubeRadius { get => default; set { } }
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

        public Vector3 Right { get => default; }
        public Vector3 Up { get => default; }
        public Vector3 Look { get => default; }
        public TorusEpsilon Epsilon { get => default; set { } }
        public float TubeRadiusEps { get => default; set { } }
        public WireRenderDescriptor WireRenderDesc => _wireRenderDesc;
        public static Vector3 ModelRight { get => default; }
        public static Vector3 ModelUp { get => default; }
        public static Vector3 ModelLook { get => default; }
        public static Vector3 ModelCenter { get => default; }

        public enum WireRenderFlags
        {
            None = 0,
            TubeSlices = 1,
            AxialSlices = 2,
            All = 3
        }

        public class WireRenderDescriptor
        {
            private WireRenderFlags _wireFlags;
            private int _numTubeSlices;
            private int _numAxialSlices;

            public int NumTubeSlices { get => default; set { } }
            public int NumAxialSlices { get => default; set { } }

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

        public TorusShape3D() { }

        public override bool Raycast(Ray ray, out float t) { t = default; return default; }
        public override void RenderSolid() { }
        public override void RenderWire() { }
        public List<Vector3> GetHrzExtents() { return default; }
        public override AABB GetAABB() { return default; }
    }
}
