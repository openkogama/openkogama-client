using System;
using UnityEngine;

namespace RTG
{
    public static class MaterialEx
    {
        public static void SetZWriteEnabled(this Material material, bool enabled) { }
        public static void SetZTestEnabled(this Material material, bool enabled) { }
        public static void SetZTestAlways(this Material material) { }
        public static void SetZTestLess(this Material material) { }
        public static void SetCullModeBack(this Material material) { }
        public static void SetCullModeFront(this Material material) { }
        public static void SetCullModeOff(this Material material) { }
        public static void SetColor(this Material material, Color color) { }
        public static void SetStencilCmpAlways(this Material material) { }
        public static void SetStencilCmpNotEqual(this Material material) { }
    }
}
