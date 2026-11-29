using System;
using UnityEngine;

namespace RTG
{
    public static class GraphicsEx
    {
        public static void DrawQuadBorder2D(Vector2 quadCenter, Vector2 quadSize, float rotationDegrees, Camera camera) { }
        public static void DrawQuad2D(Vector2 quadCenter, Vector2 quadSize, float rotationDegrees, Camera camera) { }
        public static void DrawWireBox(AABB box) { }
        public static void DrawWireCornerBox(AABB box, float wireCornerLinePercentage) { }
        public static void DrawWireBox(OBB box) { }
        public static void DrawWireCornerBox(OBB box, float wireCornerLinePercentage) { }
    }
}
