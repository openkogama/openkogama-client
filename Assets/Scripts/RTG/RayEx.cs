using System;
using UnityEngine;

namespace RTG
{
    public static class RayEx
    {
        public static Ray InverseTransform(this Ray ray, Matrix4x4 transformMatrix) { return default; }
        public static Ray Mirror(this Ray ray, Vector3 mirrorPoint) { return default; }
    }
}
