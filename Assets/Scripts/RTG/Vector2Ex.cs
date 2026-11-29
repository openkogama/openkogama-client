using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public static class Vector2Ex
    {
        public static Vector3 ConvertDirTo3D(Vector2 start, Vector2 end, Vector3 zPos, Camera camera) { return default; }
        public static Vector3 ConvertDirTo3D(Vector2 dir, Vector3 zPos, Camera camera) { return default; }
        public static Vector2 FromValue(float value) { return default; }
        public static int GetPointClosestToPoint(List<Vector2> points, Vector2 pt) { return default; }

        public static Vector2 Abs(this Vector2 v) { return default; }
        public static float AbsDot(this Vector2 v1, Vector2 v2) { return default; }
        public static Vector3 ToVector3(this Vector2 vec, float z = 0f) { return default; }
        public static Vector2 GetNormal(this Vector2 vec) { return default; }
        public static float GetDistanceToSegment(this Vector2 point, Vector2 point0, Vector2 point1) { return default; }
    }
}
