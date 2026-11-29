using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using UnityEngine;

namespace MV.WorldObject
{
    public struct IntVector : IEquatable<MV.WorldObject.IntVector>
    {
        public short x;
        public short y;
        public short z;
        public static readonly IntVector One;
        public static readonly IntVector Zero;

        public short this[int key] { get => default; set {} }

        public IntVector(short x, short y, short z) : this() { }
        public IntVector(int x, int y, int z) : this() { }
        public IntVector(float x, float y, float z) : this() { }
        static IntVector() { }

        public override bool Equals(object obj) { return default; }
        public bool Equals(IntVector iV) { return default; }
        public override int GetHashCode() { return default; }
        public static bool operator ==(IntVector a, IntVector b) { return default; }
        public static bool operator !=(IntVector a, IntVector b) { return default; }
        public Vector3 ToVector3() { return default; }
        public override string ToString() { return default; }
        public static IntVector operator -(IntVector i1) { return default; }
        public static IntVector operator +(IntVector i1, IntVector i2) { return default; }
        public static IntVector operator -(IntVector i1, IntVector i2) { return default; }
        public static IntVector operator *(int i, IntVector iV) { return default; }
        public static IntVector operator *(IntVector iV, int i) { return default; }
        public static Vector3 operator *(IntVector iV, Vector3 vector3) { return default; }
        public static IntVector operator /(IntVector iV, int i) { return default; }
    }
}
