using System;
using System.Reflection;
using System.Runtime.InteropServices;
using UnityEngine;

namespace DG.Tweening
{
    public struct Color2
    {
        public Color ca;
        public Color cb;

        public Color2(Color ca, Color cb) : this() { }

        public static Color2 operator +(Color2 c1, Color2 c2) { return default; }
        public static Color2 operator -(Color2 c1, Color2 c2) { return default; }
        public static Color2 operator *(Color2 c1, float f) { return default; }
    }
}
