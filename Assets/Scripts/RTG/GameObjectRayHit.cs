using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class GameObjectRayHit
    {
        private GameObject _hitObject;
        private Vector3 _hitPoint;
        private float _hitEnter;
        private Vector3 _hitNormal;
        private Plane _hitPlane;
        private MeshRayHit _meshRayHit;

        public GameObject HitObject { get => default; }
        public Vector3 HitPoint { get => default; }
        public float HitEnter { get => default; }
        public Vector3 HitNormal { get => default; }
        public Plane HitPlane { get => default; }
        public MeshRayHit MeshRayHit { get => default; }

        public GameObjectRayHit(Ray hitRay, UnityEngine.RaycastHit hit3D) { }
        public GameObjectRayHit(Ray hitRay, RaycastHit2D hit2D) { }
        public GameObjectRayHit(Ray hitRay, GameObject hitObject, Vector3 hitNormal, float hitEnter) { }
        public GameObjectRayHit(Ray ray, GameObject hitObject, MeshRayHit meshRayHit) { }

        public static void SortByHitDistance(List<GameObjectRayHit> hits) { }
        public static void Store(Ray hitRay, IEnumerable<RaycastHit2D> hits2D, IEnumerable<UnityEngine.RaycastHit> hits3D, List<GameObjectRayHit> hits) { }
    }
}
