using System;
using UnityEngine;

namespace RTG
{
    public class XZGridRayHit
    {
        private XZGridCell _hitCell;
        private Vector3 _hitPoint;
        private float _hitEnter;
        private Vector3 _hitNormal;
        private Plane _hitPlane;

        public XZGridCell HitCell => _hitCell;
        public Vector3 HitPoint { get => default; }
        public float HitEnter => _hitEnter;
        public Vector3 HitNormal { get => default; }
        public Plane HitPlane { get => default; }

        public XZGridRayHit(Ray ray, XZGridCell hitCell, float hitEnter) { }
    }
}
