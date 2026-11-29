using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public static class Matrix4x4Ex
    {
        public static Matrix4x4 Translation(Vector3 translation) { return default; }
        public static Matrix4x4 RotationMatrixFromRightUp(Vector3 right, Vector3 up) { return default; }

        public static Matrix4x4 GetInverse(this Matrix4x4 mtx) { return default; }
        public static Matrix4x4 GetRelativeTransform(this Matrix4x4 matrix, Matrix4x4 referenceTransform) { return default; }
        public static Vector3 GetTranslation(this Matrix4x4 matrix) { return default; }
        public static Vector3 GetScale(this Matrix4x4 matrix) { return default; }
        public static Vector3 GetNormalizedAxis(this Matrix4x4 matrix, int axisIndex) { return default; }
        public static Vector3[] GetNormalizedAxes(this Matrix4x4 matrix) { return default; }
        public static List<Vector3> TransformPoints(this Matrix4x4 matrix, List<Vector3> points) { return default; }
    }
}
