using System;
using UnityEngine;

namespace RTG
{
    public class SphereTreeNodeRayHit<T>
    {
        private SphereTreeNode<T> _hitNode;
        private Vector3 _hitPoint;
        private float _hitEnter;

        public SphereTreeNode<T> HitNode { get => default; }
        public Vector3 HitPoint { get => default; }
        public float HitEnter { get => default; }

        public SphereTreeNodeRayHit(Ray ray, SphereTreeNode<T> hitNode, float hitEnter) { }
    }
}
