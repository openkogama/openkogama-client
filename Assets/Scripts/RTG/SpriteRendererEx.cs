using System;
using UnityEngine;

namespace RTG
{
    public static class SpriteRendererEx
    {
        public static Vector3 GetWorldCenterPoint(this SpriteRenderer spriteRenderer) { return default; }
        public static Vector3 GetModelSpaceSize(this SpriteRenderer spriteRenderer) { return default; }
        public static AABB GetModelSpaceAABB(this SpriteRenderer spriteRenderer) { return default; }
        public static bool IsPixelFullyTransparent(this SpriteRenderer spriteRenderer, Vector3 worldPos) { return default; }
    }
}
