using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public class CameraViewVolume
    {
        private const int _numWorldPoints = 8;
        private const int _numWorldPlanes = 6;
        private Vector3[] _worldPoints = new Vector3[8];
        private Plane[] _worldPlanes = new Plane[6];
        private Vector2 _farPlaneSize;
        private Vector2 _nearPlaneSize;
        private AABB _worldAABB;
        private OBB _worldOBB;

        public Plane LeftPlane { get => default; }
        public Plane RightPlane { get => default; }
        public Plane BottomPlane { get => default; }
        public Plane TopPlane { get => default; }
        public Plane NearPlane { get => default; }
        public Plane FarPlane { get => default; }
        public Vector3 NearTopLeft { get => default; }
        public Vector3 NearTopRight { get => default; }
        public Vector3 NearBottomRight { get => default; }
        public Vector3 NearBottomLeft { get => default; }
        public Vector3 FarTopLeft { get => default; }
        public Vector3 FarTopRight { get => default; }
        public Vector3 FarBottomRight { get => default; }
        public Vector3 FarBottomLeft { get => default; }
        public Vector2 FarPlaneSize { get => default; }
        public Vector2 NearPlaneSize { get => default; }
        public AABB WorldAABB { get => default; }
        public OBB WorldOBB { get => default; }

        public enum VPoint
        {
            NearTopLeft = 0,
            NearTopRight = 1,
            NearBottomRight = 2,
            NearBottomLeft = 3,
            FarTopLeft = 4,
            FarTopRight = 5,
            FarBottomRight = 6,
            FarBottomLeft = 7
        }

        public enum VPlane
        {
            Left = 0,
            Right = 1,
            Bottom = 2,
            Top = 3,
            Near = 4,
            Far = 5
        }

        public CameraViewVolume() { }
        public CameraViewVolume(Camera camera) { }

        public void FromCamera(Camera camera) { }
        public List<Vector3> GetNearPlanePoints() { return default; }
        public static Plane[] GetCameraWorldPlanes(Camera camera) { return default; }
        public bool CheckAABB(AABB aabb) { return default; }
        public static bool CheckAABB(Camera camera, AABB aabb) { return default; }
        public static bool CheckAABB(Camera camera, AABB aabb, Plane[] cameraWorldPlanes) { return default; }
        private void CalculateWorldPoints(Camera camera) { }
    }
}
