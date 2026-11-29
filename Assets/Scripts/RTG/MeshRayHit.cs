using System;
using UnityEngine;

namespace RTG
{
    public class MeshRayHit
    {
        private int _hitTriangleIndex;
        private Vector3 _hitPoint;
        private float _hitEnter;
        private Vector3 _hitNormal;

        public int HitTriangleIndex { get => default; }
        public Vector3 HitPoint { get => default; }
        public float HitEnter { get => default; }
        public Vector3 HitNormal { get => default; }

        public MeshRayHit(Ray ray, int hitTriangleIndex, float hitEnter, Vector3 hitNormal) { }
    }
}
