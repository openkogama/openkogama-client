using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class QuadShape3D : Shape3D
    {
        private Shape3DRaycastMode _raycastMode;
        private Vector3 _center;
        private Vector2 _size = Vector2.one;
        private Quaternion _rotation = Quaternion.identity;
        private QuadEpsilon _epsilon;
        private WireRenderDescriptor _wireRenderDesc = new WireRenderDescriptor();

        public Vector3 Center { get => default; set { } }
        public Vector2 Size { get => default; set { } }
        public float Width { get => default; set { } }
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

        public Vector3 Right { get => default; }
        public Vector3 Up { get => default; }
        public Vector3 Look { get => default; }
        public Vector3 Normal { get => default; }
        public QuadEpsilon Epsilon { get => default; set { } }
        public Vector2 SizeEps { get => default; set { } }
        public float WidthEps { get => default; set { } }
        public float HeightEps { get => default; set { } }
        public float ExtrudeEps { get => default; set { } }
        public float WireEps { get => default; set { } }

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

        public WireRenderDescriptor WireRenderDesc => _wireRenderDesc;
        public static Vector3 ModelRight { get => default; }
        public static Vector3 ModelUp { get => default; }
        public static Vector3 ModelLook { get => default; }
        public static Vector3 ModelCenter { get => default; }
        public static Vector3 ModelNormal { get => default; }

        [Flags]
        public enum WireEdgeFlags
        {
            None = 0,
            Top = 1,
            Right = 2,
            Bottom = 4,
            Left = 8,
            All = 15
        }

        public class WireRenderDescriptor
        {
            private WireEdgeFlags _wireEdgeFlags = WireEdgeFlags.All;

            public WireEdgeFlags WireEdgeFlags
            {
                get
                {
                    return _wireEdgeFlags;
                }
                set
                {
                    _wireEdgeFlags = value;
                }
            }

            public WireRenderDescriptor() { }
        }

        public QuadShape3D() { }

        public void AlignNormal(Vector3 axis) { }
        public void AlignRight(Vector3 axis) { }
        public void AlignUp(Vector3 axis) { }
        public List<Vector3> GetCornerPoints() { return default; }
        public Vector3 GetCornerPosition(QuadCorner quadCorner) { return default; }
        public void SetCornerPointPosition(QuadCorner quadCorner, Vector3 position) { }
        public override void RenderSolid() { }
        public override void RenderWire() { }
        public override bool Raycast(Ray ray, out float t) { t = default; return default; }
        public override bool RaycastWire(Ray ray, out float t) { t = default; return default; }
        public bool ContainsPoint(Vector3 point, bool checkOnPlane) { return default; }
        public List<Vector3> GetCorners() { return default; }
        public override AABB GetAABB() { return default; }
    }
}
