using System;
using System.Reflection;
using System.Runtime.InteropServices;
using UnityEngine;

namespace DG.Tweening.Plugins.Core.PathCore
{
    [Serializable]
    public struct ControlPoint
    {
        public Vector3 a;
        public Vector3 b;

        public ControlPoint(Vector3 a, Vector3 b) : this() { }

        public static ControlPoint operator +(ControlPoint cp, Vector3 v) { return default; }
        public override string ToString() { return default; }
    }
}
