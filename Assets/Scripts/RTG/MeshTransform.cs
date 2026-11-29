using System;
using UnityEngine;

namespace RTG
{
    public class MeshTransform
    {
        private Vector3 _position;
        private Quaternion _rotation;
        private Vector3 _scale;

        public Vector3 Position { get => default; }
        public Quaternion Rotation { get => default; }
        public Vector3 Scale { get => default; }

        public MeshTransform(Vector3 position, Quaternion rotation, Vector3 scale) { }
        public MeshTransform(Transform transform) { }

        public OBB InverseTransformOBB(OBB obb) { return default; }
        public Vector3 TransformPoint(Vector3 point) { return default; }
        public Vector3 InverseTransformPoint(Vector3 point) { return default; }
    }
}
