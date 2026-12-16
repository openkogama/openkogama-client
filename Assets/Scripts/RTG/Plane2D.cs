using System;
using UnityEngine;

namespace RTG
{
    public class Plane2D
    {
        private Vector2 _normal;
        private float _distance;

        public Vector2 Normal { get => default; set { } }

        public float Distance
        {
            get
            {
                return _distance;
            }
            set
            {
                _distance = value;
            }
        }

        public Plane2D(Vector2 normal, float distance) { }
        public Plane2D(Vector2 normal, Vector2 pointOnPlane) { }

        public float GetDistanceToPoint(Vector2 point) { return default; }
        public bool Raycast(Vector2 rayOrigin, Vector2 rayDir, out float t) { t = default; return default; }
    }
}
