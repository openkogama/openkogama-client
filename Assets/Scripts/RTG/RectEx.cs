using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTG
{
    public static class RectEx
    {
        public static Rect FromCenterAndSize(Vector2 center, Vector2 size) { return default; }
        public static Rect FromPoints(IEnumerable<Vector2> points) { return default; }
        public static Rect FromTexture2D(Texture2D texture2D) { return default; }

        public static List<Vector2> GetCornerPoints(this Rect rect) { return default; }
        public static Rect PlaceBelowCenterHrz(this Rect rect, Rect other) { return default; }
        public static Rect InvertScreenY(this Rect rect) { return default; }
        public static Rect Inflate(this Rect rect, float inflateAmount) { return default; }
        public static bool ContainsAllPoints(this Rect rect, IEnumerable<Vector2> points) { return default; }
    }
}
