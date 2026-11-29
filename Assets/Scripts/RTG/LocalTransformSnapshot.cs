using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class LocalTransformSnapshot
    {
        private Transform _transform;
        private Transform _parentTransform;
        private Vector3 _localPosition;
        private Quaternion _localRotation;
        private Vector3 _localScale;

        public Transform Transform { get => default; }

        public LocalTransformSnapshot() { }

        public static List<LocalTransformSnapshot> GetSnapshotCollection(IEnumerable<GameObject> gameObjects) { return default; }
        public void Snapshot(Transform transform) { }
        public bool SameAs(Transform transform) { return default; }
        public void Apply() { }
    }
}
