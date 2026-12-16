using System;
using UnityEngine;

namespace RTG
{
    public class WorldTransformSnapshot
    {
        private Vector3 _worldPosition;
        private Quaternion _worldRotation;
        private Vector3 _worldScale;

        public Vector3 WorldPosition { get => default; }
        public Quaternion WorldRotation => _worldRotation;
        public Vector3 WorldScale { get => default; }

        public WorldTransformSnapshot() { }

        public void Snaphot(Transform transform)
        {
            if (transform != null)
            {
                _worldPosition = transform.position;
                _worldRotation = transform.rotation;
                _worldScale = transform.lossyScale;
            }
        }

        public bool SameAs(Transform transform)
        {
            return _worldPosition == transform.position && _worldRotation == transform.rotation && _worldScale == transform.lossyScale;
        }
    }
}
