using System;
using System.Reflection;
using System.Runtime.InteropServices;
using UnityEngine;

namespace DG.Tweening.Core
{
    public static class DOTweenUtils
    {
        private static Assembly[] _loadedAssemblies;
        private static readonly string[] _defAssembliesToQuery;

        static DOTweenUtils() { }

        internal static Vector3 Vector3FromAngle(float degrees, float magnitude) { return default; }
        internal static float Angle2D(Vector3 from, Vector3 to) { return default; }
        public static Vector2 GetPointOnCircle(Vector2 center, float radius, float degrees) { return default; }
        internal static bool Vector3AreApproximatelyEqual(Vector3 a, Vector3 b) { return default; }
        internal static System.Type GetLooseScriptType(string typeName) { return default; }
    }
}
