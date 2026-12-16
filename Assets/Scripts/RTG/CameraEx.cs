using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public static class CameraEx
    {
        private static List<GameObject> _objectBuffer = new List<GameObject>();

        static CameraEx() { }

        public static bool IsCurrent(this Camera camera) { return default; }
        public static float GetFrustumDistanceFromHeight(this Camera camera, float frustumHeight) { return default; }
        public static float GetFOVFromDistanceAndHeight(this Camera camera, float frustumHeight, float distance) { return default; }
        public static float GetFrustumWidthFromDistance(this Camera camera, float distance) { return default; }

        public static float GetFrustumHeightFromDistance(this Camera camera, float distance)
        {
            return 2f * distance * Mathf.Tan(camera.fieldOfView * 0.5f * Mathf.Deg2Rad);
        }

        public static AABB CalculateVolumeAABB(this Camera camera) { return default; }
        public static AABB CalculateFrustumAABB(this Camera camera) { return default; }
        public static AABB CalculateOrthoAABB(this Camera camera) { return default; }
        public static bool IsPointInFrontNearPlane(this Camera camera, Vector3 position) { return default; }
        public static Plane GetNearPlaneForward(this Camera camera) { return default; }
        public static Vector3 GetFarMidPoint(this Camera camera) { return default; }
        public static Vector3 GetFarMidOrthoTop(this Camera camera) { return default; }
        public static float GetOrthoFOV(this Camera camera) { return default; }
        public static bool IsPointFacingCamera(this Camera camera, Vector3 point, Vector3 pointNormal) { return default; }
        public static float GetPointZDistance(this Camera camera, Vector3 point) { return default; }
        public static List<Vector3> GetVisibleSphereExtents(this Camera camera, Sphere sphere) { return default; }
        public static List<Vector2> ConvertWorldToScreenPoints(this Camera camera, List<Vector3> worldPoints) { return default; }
        public static float ScreenToEstimatedWorldSize(this Camera camera, Vector3 worldPos, float screenSize) { return default; }
        public static float EstimateZoomFactor(this Camera camera, Vector3 worldPos) { return default; }
        public static float EstimateZoomFactorSpherical(this Camera camera, Vector3 worldPos) { return default; }
        public static void GetVisibleObjects(this Camera camera, CameraViewVolume viewVolume, List<GameObject> visibleObjects) { }
    }
}
