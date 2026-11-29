using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using UnityEngine;

namespace MV.WorldObject
{
    public static class QuaternionCompression
    {
        private static float degreesToByteFactor;
        private static float byteToDegreeFactor;
        private static float degToRad;
        private static float radToDeg;

        static QuaternionCompression() { }

        public static byte[] ToBytes(Quaternion quaternion) { return default; }
        public static Quaternion ToQuaternion(byte[] eulerAnglesByteRange) { return default; }
        private static Vector3 ToEuler(Quaternion q1) { return default; }
        private static Quaternion FromEuler(Vector3 eulerAngles) { return default; }
        private static Vector3 NormalizeAngles(Vector3 angles) { return default; }
        private static float NormalizeAngle(float angle) { return default; }
    }
}
