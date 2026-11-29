using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using UnityEngine;

namespace MV.WorldObject
{
    public static class TransformHelper
    {
        public static Vector3 GetPosition(Dictionary<byte, object> positionData) { return default; }
        public static Quaternion GetRotation(Dictionary<byte, object> rotationData) { return default; }
        public static void SetPosition(Vector3 position, Dictionary<byte, object> data) { }
        public static void SetRotation(Quaternion rotation, Dictionary<byte, object> data) { }
        public static void SetScale(Vector3 scale, Dictionary<byte, object> data) { }
    }
}
