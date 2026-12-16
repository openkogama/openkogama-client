using System;
using UnityEngine;

namespace RTG
{
    public class BoxShape3D : Shape3D
    {
        private WireRenderDescriptor _wireRenderDesc = new WireRenderDescriptor();
        private Vector3 _size = Vector3.one;
        private Vector3 _center;
        private Quaternion _rotation = Quaternion.identity;
        private BoxEpsilon _epsilon;

        public Vector3 Size { get => default; set { } }
        public float Width { get => default; set { } }
        public float Height { get => default; set { } }
        public float Depth { get => default; set { } }
        public Vector3 Extents { get => default; }
        public Vector3 Center { get => default; set { } }
        public BoxEpsilon Epsilon { get => default; set { } }
        public Vector3 SizeEps { get => default; set { } }
        public float WidthEps { get => default; set { } }
        public float HeightEps { get => default; set { } }
        public float DepthEps { get => default; set { } }
        public Vector3 Min { get => default; set { } }
        public Vector3 Max { get => default; set { } }
        public Quaternion Rotation { get => default; set { } }
        public Vector3 Right { get => default; }
        public Vector3 Up { get => default; }
        public Vector3 Look { get => default; }
        public WireRenderDescriptor WireRenderDesc => _wireRenderDesc;
        public static Vector3 ModelRight { get => default; }
        public static Vector3 ModelUp { get => default; }
        public static Vector3 ModelLook { get => default; }
        public static Vector3 ModelCenter { get => default; }

        public enum WireRenderMode
        {
            Wire = 0,
            WireCorners = 1
        }

        public class WireRenderDescriptor
        {
            private float _cornerLinePercentage = 0.2f;
            private WireRenderMode _wireMode;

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

            public float CornerLinePercentage { get => default; set { } }

            public WireRenderDescriptor() { }
        }

        public BoxShape3D() { }

        public void FromOBB(OBB obb) { }
        public float GetSizeAlongDirection(Vector3 direction) { return default; }
        public void AlignWidth(Vector3 axis) { }
        public void AlignHeight(Vector3 axis) { }
        public void AlignDepth(Vector3 axis) { }
        public Vector3 GetFaceCenter(BoxFace boxFace) { return default; }
        public void SetFaceCenter(BoxFace boxFace, Vector3 newCenter) { }
        public override void RenderSolid() { }
        public override void RenderWire() { }
        public override bool Raycast(Ray ray, out float t) { t = default; return default; }
        public override AABB GetAABB() { return default; }
        public OBB GetOBB() { return default; }
        public bool ContainsPoint(Vector3 point) { return default; }
    }
}
